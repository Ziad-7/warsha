using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;

// Lobby proves membership. A member publishes only the digest of their random session ticket.
// Never send a UGS access token to a game host.
public sealed class CloudRoom : IDisposable {
    NetworkDriver driver;
    NetworkPipeline reliable;
    Lobby lobby;
    string relayCode, ticket=Guid.NewGuid().ToString("N");
    public string Code=>lobby.LobbyCode;
    public string Identity=>AuthenticationService.Instance.PlayerId;
    public bool hosting,disposed;
    float heartbeat,refresh;
    bool fetching;
    CafeServer server;
    public RoomWire local;
    class Peer {
        public RoomWire wire=new RoomWire();
        public Queue<byte[]> queue=new Queue<byte[]>();
        public Packet login;
        public bool connected;
    }
    readonly Dictionary<NetworkConnection,Peer> peers=new Dictionary<NetworkConnection,Peer>();
    static string Digest(string key){
        using var hash=System.Security.Cryptography.SHA256.Create();
        return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(key)));
    }
    public async Task Open(CafeServer host,string code,Packet login,string profile){
        hosting=host!=null;server=host;
        if(UnityServices.State!=ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync(new InitializationOptions().SetProfile(profile));
        if(!AuthenticationService.Instance.IsSignedIn)await AuthenticationService.Instance.SignInAnonymouslyAsync();
        if(disposed)return;
        if(hosting){
            var allocation=await RelayService.Instance.CreateAllocationAsync(11);
            relayCode=await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            if(disposed)return;
            Start(allocation.ToRelayServerData("wss"));
            lobby=await LobbyService.Instance.CreateLobbyAsync("Warsha",12,new CreateLobbyOptions{
                IsPrivate=true,Data=new Dictionary<string,DataObject>{
                    {"relay",new DataObject(DataObject.VisibilityOptions.Member,relayCode)},
                    {"version",new DataObject(DataObject.VisibilityOptions.Member,Packet.Version.ToString())}
                }});
            if(disposed){Leave();return;}
            heartbeat=Time.realtimeSinceStartup+12;
            local=new RoomWire();
            var endpoint=new RoomWire{owner=true,identity=Identity,transmit=p=>local.Feed(p)};
            local.transmit=endpoint.Feed;host.Accept(endpoint);local.Send(login);
        }else{
            var user=new Player(id:Identity,data:new Dictionary<string,PlayerDataObject>{
                {"ticket",new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member,Digest(ticket))}
            });
            lobby=await LobbyService.Instance.JoinLobbyByCodeAsync(code,new JoinLobbyByCodeOptions{Player=user});
            if(disposed){Leave();return;}
            if(lobby.Data["version"].Value!=Packet.Version.ToString())throw new InvalidOperationException("Version mismatch");
            relayCode=lobby.Data["relay"].Value;
            await Resume(login);
        }
    }
    public async Task Resume(Packet login){
        CloseDriver();
        var allocation=await RelayService.Instance.JoinAllocationAsync(relayCode);
        if(disposed)return;
        Start(allocation.ToRelayServerData("wss"));
        var peer=Attach(driver.Connect(allocation.ToRelayServerData("wss").Endpoint));
        local=peer.wire;
        login.identity=Identity;login.proof=ticket;
        local.Send(login);
    }
    string relayState;
    void Start(RelayServerData data){
        var settings=new NetworkSettings();
        settings.WithRelayParameters(ref data);
        driver=NetworkDriver.Create(new WebSocketNetworkInterface(),settings);settings.Dispose();
        reliable=driver.CreatePipeline(typeof(ReliableSequencedPipelineStage));
        if(driver.Bind(NetworkEndpoint.AnyIpv4)!=0||(hosting&&driver.Listen()!=0))
            throw new InvalidOperationException("Transport bind failed");
    }
    Peer Attach(NetworkConnection connection){
        Debug.Log("Relay peer attached "+hosting);
        var peer=new Peer{connected=hosting};
        peers.Add(connection,peer);
        peer.wire.transmit=p=>{
            var data=Encode(p);
            if(data.Length>1100){peer.wire.Dispose();return;}
            if(p.op=="audio"||p.op=="voice"||p.op=="move"||p.op=="pose"){
                if(peer.connected)Write(connection,NetworkPipeline.Null,data);
            }else if(peer.queue.Count<96)peer.queue.Enqueue(data);
            else peer.wire.Dispose();
        };
        return peer;
    }
    // Relay frames carry voice in binary so they fit without JSON or base64 expansion.
    public static byte[] Encode(Packet p){
        if(p.op!="audio"&&p.op!="voice")return Encoding.UTF8.GetBytes(JsonUtility.ToJson(p));
        var block=Convert.FromBase64String(p.text);
        var bytes=new byte[13+block.Length];
        bytes[0]=(byte)(p.op=="voice"?1:2);
        Buffer.BlockCopy(BitConverter.GetBytes(p.a),0,bytes,1,4);
        Buffer.BlockCopy(BitConverter.GetBytes(p.b),0,bytes,5,4);
        Buffer.BlockCopy(BitConverter.GetBytes(p.seq),0,bytes,9,4);
        Buffer.BlockCopy(block,0,bytes,13,block.Length);
        return bytes;
    }
    static Packet Decode(byte[] bytes){
        if(bytes.Length==493&&(bytes[0]==1||bytes[0]==2))
            return new Packet(bytes[0]==1?"voice":"audio",BitConverter.ToInt32(bytes,1),Convert.ToBase64String(bytes,13,480)){
                b=BitConverter.ToInt32(bytes,5),seq=BitConverter.ToInt32(bytes,9)};
        return JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(bytes));
    }
    bool Write(NetworkConnection c,NetworkPipeline pipe,byte[] data){
        if(driver.BeginSend(pipe,c,out var writer,data.Length)!=0)return false;
        foreach(byte b in data)writer.WriteByte(b);
        return driver.EndSend(writer)>=0;
    }
    public void Tick(){
        if(!driver.IsCreated||disposed)return;
        driver.ScheduleUpdate().Complete();
        string state=driver.GetRelayConnectionStatus().ToString();
        if(state!=relayState){Debug.Log("Relay state "+state);relayState=state;}
        if(hosting){
            NetworkConnection incoming;
            while((incoming=driver.Accept()).IsCreated)Attach(incoming);
            if(lobby!=null&&Time.realtimeSinceStartup>=heartbeat){
                heartbeat=Time.realtimeSinceStartup+12;Pulse();
            }
        }
        NetworkEvent.Type type;
        while((type=driver.PopEvent(out var c,out var input))!=NetworkEvent.Type.Empty){
            if(!peers.TryGetValue(c,out var peer))continue;
            if(type==NetworkEvent.Type.Disconnect){Debug.LogWarning("Relay peer lost "+(input.Length>0?input.ReadByte():0));peer.wire.Dispose();continue;}
            if(type==NetworkEvent.Type.Connect){Debug.Log("Relay peer connected");peer.connected=true;continue;}
            if(type!=NetworkEvent.Type.Data||input.Length>1100)continue;
            var bytes=new byte[input.Length];
            for(int i=0;i<bytes.Length;i++)bytes[i]=input.ReadByte();
            try{
                var packet=Decode(bytes);
                if(hosting&&peer.wire.identity==null){
                    if(packet.op=="join"&&packet.proof?.Length==32){peer.login=packet;Debug.Log("Relay join received");}
                }else peer.wire.Feed(packet);
            }catch(Exception){peer.wire.Dispose();}
        }
        foreach(var entry in new List<KeyValuePair<NetworkConnection,Peer>>(peers)){
            var peer=entry.Value;
            if(hosting&&peer.wire.identity==null&&Time.realtimeSinceStartup-peer.wire.last>12)peer.wire.Dispose();
            if(peer.wire.closed){driver.Disconnect(entry.Key);peers.Remove(entry.Key);continue;}
            if(peer.login!=null&&!fetching&&Time.realtimeSinceStartup>=refresh)Verify();
            while(peer.connected&&peer.queue.Count>0&&Write(entry.Key,reliable,peer.queue.Peek()))peer.queue.Dequeue();
        }
    }
    async void Verify(){
        fetching=true;
        try{
            var updated=await LobbyService.Instance.GetLobbyAsync(lobby.Id);
            if(disposed)return;
            foreach(var peer in peers.Values){
                var p=peer.login;if(p==null)continue;
                var user=updated.Players.Find(x=>x.Id==p.identity);
                if(user?.Data==null||!user.Data.TryGetValue("ticket",out var proof)||proof.Value!=Digest(p.proof)){
                    Debug.LogWarning("Lobby member rejected "+(user!=null));peer.wire.Dispose();continue;
                }
                Debug.Log("Lobby member verified");peer.wire.identity=user.Id;peer.login=null;p.proof=null;
                server.Accept(peer.wire);peer.wire.Feed(p);
            }
        }catch(Exception){Debug.LogWarning("Room membership check unavailable");}
        finally{fetching=false;refresh=Time.realtimeSinceStartup+1.2f;}
    }
    async void Pulse(){
        try{await LobbyService.Instance.SendHeartbeatPingAsync(lobby.Id);}
        catch(Exception){Debug.LogWarning("Lobby heartbeat failed");}
    }
    public async void Remove(string id){
        try{await LobbyService.Instance.RemovePlayerAsync(lobby.Id,id);}catch(Exception){Debug.LogWarning("Lobby departure unavailable");}
    }
    void Leave(){
        if(hosting)Delete();else Remove(Identity);
    }
    async void Delete(){
        try{await LobbyService.Instance.DeleteLobbyAsync(lobby.Id);}catch(Exception){Debug.LogWarning("Lobby will expire");}
    }
    void CloseDriver(){
        if(driver.IsCreated)driver.Dispose();
        peers.Clear();
    }
    public void Dispose(){
        if(disposed)return;
        if(!hosting&&driver.IsCreated&&local!=null&&!local.closed){
            local.Send(new Packet("leave"){seq=int.MaxValue});
            Tick();driver.ScheduleUpdate().Complete();
        }
        disposed=true;CloseDriver();if(lobby!=null)Leave();
    }
}

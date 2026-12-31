using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

[Serializable] public class Packet {
    public string op,text,label,identity,proof;
    public int seq;
    public const int Version=4;
    public int id,a,b,c,d;
    public Vector3 pos,velocity,look;
    public bool grounded,sip,placed;
    public string action;
    public float yaw;
    public int[] tiles,chain;
    public Packet(string kind,int value=0,string data=null){op=kind;a=value;text=data;}
}

// Length-limited UTF8 lines. Only the main thread handles game state.
public sealed class RoomWire : IDisposable {
    public const int Port=31761;
    readonly TcpClient socket;
    readonly byte[] read=new byte[16384];
    int used;
    readonly Queue<byte[]> writes=new Queue<byte[]>();
    int offset;
    System.Threading.Tasks.Task connecting;
    public bool closed;
    public int id;
    public float last=Time.realtimeSinceStartup;
    readonly Queue<Packet> inbox=new Queue<Packet>();
    public Action<Packet> transmit;
    public string identity;
    public bool owner;
    public RoomWire(){}
    public void Feed(Packet p){
        if(inbox.Count>=192||p==null||string.IsNullOrEmpty(p.op))Dispose();
        else inbox.Enqueue(p);
    }
    public RoomWire(TcpClient accepted){socket=accepted;Setup();}
    public RoomWire(string address){
        socket=new TcpClient(AddressFamily.InterNetwork);
        connecting=socket.ConnectAsync(IPAddress.Parse(address),Port);
    }
    void Setup(){socket.NoDelay=true;socket.Client.Blocking=false;}
    public void Send(Packet p){
        if(closed)return;
        if(socket==null){transmit?.Invoke(p);return;}
        if(writes.Count>=96){Dispose();return;}
        writes.Enqueue(Encoding.UTF8.GetBytes(JsonUtility.ToJson(p)+"\n"));
    }
    public void Poll(Action<Packet> handle){
        if(closed)return;
        if(Time.realtimeSinceStartup-last>20){Debug.LogWarning("Room wire idle");Dispose();return;}
        try{
            if(socket==null){
                while(!closed&&inbox.Count>0){last=Time.realtimeSinceStartup;handle(inbox.Dequeue());}
                return;
            }
            if(connecting!=null){
                if(!connecting.IsCompleted)return;
                connecting.GetAwaiter().GetResult();connecting=null;Setup();
            }
            var s=socket.Client;
            for(int n=0;n<32&&writes.Count>0 && s.Poll(0,SelectMode.SelectWrite);n++){
                var bytes=writes.Peek();offset+=s.Send(bytes,offset,bytes.Length-offset,SocketFlags.None);
                if(offset==bytes.Length){writes.Dequeue();offset=0;}
            }
            for(int n=0;n<4&&!closed&&s.Poll(0,SelectMode.SelectRead);n++){
                int len=s.Receive(read,used,read.Length-used,SocketFlags.None);
                if(len<=0){Dispose();return;}
                used+=len;int start=0;
                for(int i=0;i<used&&!closed;i++)if(read[i]==10){
                    if(i-start>8192){Dispose();return;}
                    var msg=JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(read,start,i-start));
                    if(msg==null||string.IsNullOrEmpty(msg.op)){Dispose();return;}
                    last=Time.realtimeSinceStartup;handle(msg);start=i+1;
                }
                Buffer.BlockCopy(read,start,read,0,used-start);used-=start;
                if(used>8192)Dispose();
            }
        }catch(SocketException e)when(e.SocketErrorCode==SocketError.WouldBlock){}
        catch(Exception e){Debug.LogWarning("Room link stopped: "+e.GetType().Name);Dispose();}
    }
    public void Dispose(){closed=true;socket?.Close();}
}

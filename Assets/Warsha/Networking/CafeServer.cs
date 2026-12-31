using System;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using UnityEngine;

public sealed class CafeServer : IDisposable {
    class Guest {
        public RoomWire link;
        public string name;
        public bool ready;
        public int request,cash,pc,drinkFrom;
        public float expires,sipUntil;
        public bool placed;
        public float until;
        public Packet pose;
        public bool incoming;public int chair=-1,order=-1,sips,bill,call,ring,challenge;
        public float ringAt,readyAt,window;
        public int messages;
        public Match watch;
        public int payer;public int Id=>link.id;
        public void Send(Packet p)=>link.Send(p);
    }
    class Match {
        public Guest one,two,turn;
        public DominoRound game=new DominoRound();
        public HashSet<int> again=new HashSet<int>();
        public bool Includes(Guest g)=>g==one||g==two;
    }
    readonly List<Guest> guests=new List<Guest>();
    readonly List<Match> matches=new List<Match>();
    readonly Cafe.Seat[] places;
    readonly int[] prices;
    readonly TcpListener listener;
    readonly string code;
    public readonly string ownerTicket=Guid.NewGuid().ToString("N");
    public int startingCash=20;
    int serial=600;
    float tick,lastOrder;
    public CafeServer(string secret,Cafe.Seat[] seats,int[] costs,bool localOnly,bool internet=false){
        places=seats;prices=costs;code=secret;
        if(internet)return;
        listener=new TcpListener(localOnly?IPAddress.Loopback:IPAddress.Any,RoomWire.Port);listener.Start(16);
    }
    readonly HashSet<string> kicked=new HashSet<string>();
    public Action<string> remove;
    public void Accept(RoomWire link){
        if(guests.Count>=26)link.Dispose();else guests.Add(new Guest{link=link});
    }
    public void Dispose(){listener?.Stop();foreach(var g in guests)g.link.Dispose();}
    public static bool Private(IPAddress address){
        var b=address.GetAddressBytes();
        return b.Length==4&&(b[0]==127||b[0]==10||b[0]==192&&b[1]==168||b[0]==172&&b[1]>=16&&b[1]<=31);
    }
    float rosterAt;
    public void Pump(){
        if(listener!=null&&listener.Pending()){
            var conn=listener.AcceptTcpClient();
            if(!Private(((IPEndPoint)conn.Client.RemoteEndPoint).Address)||guests.Count>=16)conn.Close();else guests.Add(new Guest{link=new RoomWire(conn)});
        }
        foreach(var g in guests.ToArray())g.link.Poll(p=>Handle(g.Id==0?g:Find(g.Id)??g,p));
        for(int i=guests.Count-1;i>=0;i--){
            var g=guests[i];
            if(g.link.closed){
                if(g.Id!=0&&g.link.identity!=null&&!kicked.Contains(g.link.identity)){
                    if(g.until==0){Hang(g);g.until=Time.realtimeSinceStartup+35;}
                    if(Time.realtimeSinceStartup<g.until)continue;
                    remove?.Invoke(g.link.identity);
                }
                LeaveTable(g);Hang(g);guests.RemoveAt(i);
                if(g.Id!=0)Broadcast(new Packet("gone",g.Id));
            }
        }
        float now=Time.realtimeSinceStartup;
        if(now>=rosterAt){
            rosterAt=now+1;
            foreach(var x in guests)if(x.Id!=0)Broadcast(new Packet("member",x.Id,x.name){b=x.ready?1:0,c=x.link.closed?1:0});
        }
        if(now<tick)return;tick=now+.066f;
        foreach(var g in guests){
            if(g.Id==0)continue;
            if(g.ring!=0&&now-g.ringAt>23)Hang(g);
            if(g.readyAt>0&&now>=g.readyAt){g.readyAt=0;g.sips=3;g.placed=true;}
            g.Send(new Packet("bill",g.bill){yaw=hour,b=g.cash});
            g.pose.label=g.pc>0?"pc/"+g.pc:"";g.pose.placed=g.placed;g.pose.sip=g.sipUntil>now;g.pose.id=g.Id;g.pose.b=g.chair;g.pose.c=g.sips;g.pose.d=g.order;
            Broadcast(g.pose);
            if(g==guests[0])Broadcast(new Packet("alive"));
        }
    }
    void Broadcast(Packet p){foreach(var g in guests)if(g.Id>0)g.Send(p);}
    Guest Find(int id)=>id>0?guests.Find(g=>g.Id==id):null;
    Vector3 Place(Guest g)=>g.chair<0?g.pose.pos:places[g.chair].Place;
    Vector3 Head(Guest g)=>Place(g)+Vector3.up*(g.chair<0?1.55f:1.13f);
    bool Same(Guest a,Guest b)=>b!=null&&a!=b&&a.chair>=0&&b.chair>=0&&
        (places[a.chair].Cup-places[b.chair].Cup).sqrMagnitude<.9f;
    void Act(Guest g,string action){g.pose.seq++;g.pose.action=action;}
    // Server-side hook only. Never include private assignments in the public actor frame.
    public void AssignMission(int actor,string assignment){
        if(!string.IsNullOrWhiteSpace(assignment)&&assignment.Length<=80)
            Find(actor)?.Send(new Packet("mission",0,assignment));
    }
    void Message(Guest g,string s)=>g.Send(new Packet("note",0,s));
    void Hang(Guest g){
        var other=Find(g.call!=0?g.call:g.ring);
        if(other!=null){other.Send(new Packet("end",g.Id));other.call=other.ring=0;}
        if(g.call!=0||g.ring!=0)g.Send(new Packet("end"));
        g.call=g.ring=0;
    }
    void End(Guest g){
        var m=matches.Find(x=>x.Includes(g));if(m==null)return;
        foreach(var spectator in guests)if(spectator.watch==m){spectator.watch=null;spectator.Send(new Packet("finish"));}
        matches.Remove(m);m.one.Send(new Packet("finish"));m.two.Send(new Packet("finish"));
    }
    void LeaveTable(Guest g){
        End(g);g.challenge=0;
        foreach(var other in guests)if(other.challenge==g.Id)other.challenge=0;
        g.chair=g.order=-1;g.sips=g.drinkFrom=0;g.readyAt=0;g.placed=false;
        foreach(var peer in guests)if(peer.drinkFrom==g.Id)peer.drinkFrom=0;
    }
    void State(Match m){
        var game=m.game;
        foreach(var g in guests){
            if(g.Id==0)continue;
            bool a=g==m.one;bool watching=!m.Includes(g);
            if(watching){
                if(g.watch==m)g.Send(new Packet("watching",m.one.Id,"Watching   #"+m.one.Id+" / #"+m.two.Id+"    •    "+(game.done?"Round over":"Turn #"+m.turn.Id)){chain=game.chain.ToArray(),b=game.rival.Count,c=game.wins,d=game.losses});
                continue;
            }
            var other=a?m.two:m.one;
            g.Send(new Packet("board",other.Id,game.done?(game.message=="Draw"?"Draw":(game.message=="You win")==a?"You win":"You lose"):
                (m.turn==g?"Your turn":"Waiting for opponent")){
                id=m.turn.Id,b=(a?game.rival:game.hand).Count,c=a?game.wins:game.losses,d=a?game.losses:game.wins,
                tiles=(a?game.hand:game.rival).ToArray(),chain=game.chain.ToArray(),yaw=game.done?1:0});
        }
    }
    void Handle(Guest g,Packet p){
        float now=Time.realtimeSinceStartup;
        if(now-g.window>1){g.window=now;g.messages=0;}
        if(++g.messages>105){g.link.Dispose();return;}
        if(g.Id==0){
            if(p.c!=Packet.Version||p.op!="join"||p.text!=code||p.a<0||p.a>=7){g.link.Dispose();return;}
            if(g.link.identity!=null){
                if(kicked.Contains(g.link.identity)){g.link.Dispose();return;}
                var old=guests.Find(x=>x!=g&&x.Id>0&&x.link.identity==g.link.identity);
                if(old!=null){
                    var id=old.Id;
                    Hang(old);old.link.Dispose();old.link=g.link;old.link.id=id;old.until=0;
                    guests.Remove(g);
                    old.Send(new Packet("hello",id){pos=Place(old)});
                    if(old.pc!=0)old.Send(new Packet("pc",old.pc));
                    foreach(var match in matches)if(match.Includes(old))State(match);
                    return;
                }
            }
            if(guests.FindAll(x=>x.Id!=0).Count>=12){g.link.Dispose();return;}
            if(listener!=null)g.link.owner=p.proof==ownerTicket;
            g.link.id=++serial;g.cash=Mathf.Clamp(startingCash,0,10000);
            g.name=System.Text.RegularExpressions.Regex.Replace(p.label??"","[^\\p{L}0-9 _-]","").Trim();
            if(g.name.Length>16)g.name=g.name.Substring(0,16);
            if(g.name.Length==0)g.name="Friend";
            rosterAt=0;
            g.pose=new Packet("pose",p.a){pos=spawn+Vector3.right*((g.Id-601)%4)*.65f};
            g.Send(new Packet("hello",g.Id){pos=spawn+Vector3.right*((g.Id-601)%4)*.65f});
            return;
        }
        if(p.op!="move"&&p.op!="voice"){
            if(p.seq<=g.request)return;
            g.request=p.seq;
        }
        var target=Find(p.a);
        if(target==g)target=null;
        var m=matches.Find(x=>x.Includes(g));
        switch(p.op){
        case "ping":g.Send(new Packet("pong"){yaw=p.yaw});break;
        case "ready":g.ready=!g.ready;rosterAt=0;break;
        case "kick":
            if(g.link.owner&&target!=null){
                if(target.link.identity!=null){kicked.Add(target.link.identity);remove?.Invoke(target.link.identity);}
                target.link.Dispose();
            }break;
        case "leave":g.link.identity=null;g.link.Dispose();break;
        case "pc":
            if(p.a==0){g.pc=0;break;}
            if(g.chair>=0||p.a!=Cafe.Station(Place(g))||!RoomAnchors.Points.ContainsKey("pc/"+p.a))break;
            if(guests.Exists(x=>x!=g&&x.pc==p.a)){Message(g,"PC occupied");break;}
            g.pc=p.a;g.Send(new Packet("pc",g.pc));break;
        case "interact":
            if(p.text==null||!RoomAnchors.Points.TryGetValue(p.text,out var point)||(Place(g)-point).sqrMagnitude>2.25f)break;
            if(RoomAnchors.Market(p.text)){
                if(g.cash<1){Message(g,"Need 1 LE");break;}
                g.cash--;Message(g,"Bought bread • 1 LE");Act(g,"Purchase");
            }else{
                Act(g,p.text.StartsWith("Anchor_Door")?"Knock":"Inspect");
                Message(g,g.pose.action);
            }
            break;
        case "ask":
            if(target!=null&&!target.link.closed){
                target.Send(new Packet("request",g.Id));Message(g,"Asked for 1 LE");
            }break;
        case "gift":
            if(target==null||target.link.closed||g.cash<1){Message(g,"Transfer unavailable");break;}
            g.cash--;target.cash++;Message(g,"Sent 1 LE");Message(target,g.name+" sent 1 LE");break;
        case "pass":
            var friend=guests.Find(x=>Same(g,x)&&!x.link.closed&&x.order<0);
            if(g.sips==0||friend==null){Message(g,"Need a drink and an empty place");break;}
            friend.drinkFrom=g.Id;friend.expires=now+12;
            friend.Send(new Packet("drinkOffer",g.Id));Message(g,"Drink offered");break;
        case "receive":
            if(target==null||g.drinkFrom!=target.Id||now>g.expires||!Same(g,target)||target.sips<1||g.order>=0)break;
            g.drinkFrom=0;
            if(p.b==0){Message(target,"Drink refused");break;}
            g.placed=true;g.sips=target.sips;g.order=target.order;target.order=-1;target.sips=0;
            Act(target,"Handoff");Act(g,"Receive");break;
        case "place":
            if(g.sips>0&&g.chair>=0){g.placed=!g.placed;Act(g,g.placed?"Place":"Pickup");}break;
        case "move":
            if(p.pos.sqrMagnitude<10000 && Mathf.Abs(p.yaw)<1000 && (g.pose.pos-p.pos).sqrMagnitude<16){
                if(g.chair<0&&g.pc==0)g.pose.pos=p.pos;
                g.pose.yaw=p.yaw;
                if(p.look.sqrMagnitude<=1.01f)g.pose.look=p.look;
                if(p.velocity.sqrMagnitude<144)g.pose.velocity=p.velocity;
                g.pose.grounded=p.grounded;
                int emote=Mathf.Clamp(p.a,0,9);
                if(emote>0&&emote<9&&g.pose.text!=emote.ToString())Act(g,"Gesture"+emote);
                g.pose.text=emote.ToString();
            }break;
        case "seat":
            if(g.pc!=0||g.chair>=0||p.a<0||p.a>=places.Length||(places[p.a].Place-g.pose.pos).sqrMagnitude>4){Message(g,"Move closer");break;}
            if(guests.Exists(x=>x.chair==p.a)){Message(g,"Seat taken");break;}
            g.chair=p.a;break;
        case "stand":LeaveTable(g);break;
        case "buy":
            var buyer=p.b==0?g:Find(p.b);
            if(buyer==null||buyer!=g&&!Same(g,buyer)||buyer.chair<0||buyer.order!=-1||p.a<0||p.a>=prices.Length)break;
            if(g.cash<prices[p.a]){Message(g,"Not enough cash");break;}
            g.cash-=prices[p.a];g.bill+=prices[p.a];
            buyer.order=p.a;lastOrder=Mathf.Max(now,lastOrder)+2.4f;buyer.readyAt=lastOrder;
            buyer.payer=g.Id;
            break;
        case "sip":
            if(g.sips>0&&now>=g.sipUntil){
                g.sipUntil=now+.8f;Act(g,"Sip");g.placed=true;
                if(--g.sips==0)g.order=-1;
            }break;
        case "pay":Message(g,"Settled "+g.bill+" LE");g.bill=0;break;
        case "sms":
            if(target!=null&&!target.link.closed&&p.text!=null&&p.text.Length>0&&p.text.Length<=55){target.Send(new Packet("sms",g.Id,p.text));Message(g,"Delivered to room link");}
            else Message(g,"Contact unavailable");break;
        case "dial":
            if(target==null||target.link.closed||target.ring!=0||target.call!=0||g.ring!=0||g.call!=0){Message(g,"Line busy");break;}
            g.incoming=false;target.incoming=true;g.ring=target.Id;target.ring=g.Id;g.ringAt=target.ringAt=now;
            target.Send(new Packet("ring",g.Id));g.Send(new Packet("dialing",target.Id));break;
        case "answer":
            if(target!=null&&g.ring==target.Id&&target.ring==g.Id&&g.incoming){
                g.call=target.Id;target.call=g.Id;g.ring=target.ring=0;
                g.Send(new Packet("call",target.Id));target.Send(new Packet("call",g.Id));
            }break;
        case "hang":Hang(g);break;
        case "voice":
            if(p.b!=g.call||p.text==null||p.text.Length!=640||g.ring!=0)break;
            if(!Convert.TryFromBase64String(p.text,new byte[480],out var bytes)||bytes!=480)break;
            foreach(var peer in guests)if(peer.Id!=0&&peer!=g&&(g.call!=0?peer.Id==g.call:peer.call==0&&
                Vector3.Distance(Head(g),Head(peer))<VoiceFrame.Range(p.a)))peer.Send(new Packet("audio",g.Id,p.text){seq=p.seq,b=g.call!=0?2:p.a==1?1:p.a==3?3:0});
            break;
        case "watch":
            if(m!=null)break;
            g.watch=matches.Find(x=>Vector3.Distance(Place(g),Place(x.one))<5);
            if(g.watch!=null)State(g.watch);else Message(g,"No match within 5 metres");break;
        case "challenge":
            var foe=guests.Find(x=>Same(g,x)&&!matches.Exists(r=>r.Includes(x)));
            if(m!=null||foe==null){Message(g,"A second player must sit at this table");break;}
            foe.challenge=g.Id;foe.Send(new Packet("offer",g.Id));Message(g,"Challenge sent");break;
        case "decline":Find(g.challenge)?.Send(new Packet("note",0,"Challenge declined"));g.challenge=0;break;
        case "accept":
            if(m!=null||!Same(g,target)||g.challenge!=p.a||matches.Exists(r=>r.Includes(target)))break;
            g.watch=target.watch=null;
            m=new Match{one=target,two=g,turn=target};matches.Add(m);g.challenge=target.challenge=0;m.game.Deal();State(m);break;
        case "play":
            if(m==null||m.turn!=g||m.game.done||p.a< -1)break;
            if(!m.game.Move(p.a,p.b==1,g==m.one)){Message(g,"Illegal move");break;}
            m.turn=g==m.one?m.two:m.one;State(m);break;
        case "rematch":
            if(m==null||!m.game.done)break;
            m.again.Add(g.Id);Message(g,"Rematch requested");
            if(m.again.Count==2){m.again.Clear();m.game.Deal();State(m);}break;
        case "quitgame":g.watch=null;g.Send(new Packet("finish"));End(g);break;
        }
    }
    public float hour;public Vector3 spawn;
}

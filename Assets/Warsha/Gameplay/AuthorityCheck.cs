using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public partial class Cafe {
    IEnumerator AuthorityCheck(){
        yield return new WaitForSecondsRealtime(2);
        int seq=0;
        void Check(bool ok,string name){
            Debug.Log("AUTHORITY "+name+" "+ok);
            if(!ok){Application.Quit(3);throw new System.InvalidOperationException(name);}
        }
        using var room=new CafeServer("probe",seats,prices,true,true){spawn=seats[5].Place};
        var boxes=new Dictionary<string,List<Packet>>();
        RoomWire Join(string name,bool owner=false,int version=Packet.Version){
            var messages=boxes[name]=new List<Packet>();
            var wire=new RoomWire{identity=name,owner=owner,transmit=p=>messages.Add(JsonUtility.FromJson<Packet>(JsonUtility.ToJson(p)))};
            room.Accept(wire);wire.Feed(new Packet("join",0,"probe"){label=name,c=version});room.Pump();
            return wire;
        }
        void Act(RoomWire who,string op,int a=0,int b=0,string text=null){
            who.Feed(new Packet(op,a,text){b=b,seq=++seq});room.Pump();
        }
        void Walk(RoomWire who,Vector3 from,Vector3 to){
            int n=Mathf.CeilToInt(Vector3.Distance(from,to)/2)+1;
            for(int i=1;i<=n;i++)who.Feed(new Packet("move"){pos=Vector3.Lerp(from,to,(float)i/n)});
            room.Pump();
        }
        IEnumerator Tick(){yield return new WaitForSecondsRealtime(.12f);room.Pump();}
        Packet Last(string name,string op)=>boxes[name].LastOrDefault(p=>p.op==op);
        Check(Join("stale",false,2).closed,"version rejected");
        var a=Join("A",true);var b=Join("B");
        a.Feed(new Packet("seat",5){seq=++seq});b.Feed(new Packet("seat",5){seq=++seq});room.Pump();
        Check(Last("B","note")?.text=="Seat taken","simultaneous chair");
        Walk(b,seats[5].Place,seats[4].Place);Act(b,"seat",4);
        Act(a,"buy",0);
        var c=Join("C");
        yield return Tick();
        Check(boxes["C"].Any(p=>p.op=="pose"&&p.id==a.id&&p.b==5),"late join");
        Act(a,"sms",b.id,0,"private");Act(a,"dial",b.id);Act(b,"answer",a.id);
        string audio=VoiceFrame.Encode(new float[480]);
        for(int j=0;j<10;j++){
            yield return new WaitForSecondsRealtime(.05f);
            if(j%5!=0)Act(a,"voice",0,b.id,audio);
        }
        Check(boxes["B"].Count(p=>p.op=="audio")==8&&Last("B","sms")!=null&&
            !boxes["C"].Any(p=>p.op=="audio"||p.op=="sms"||p.op=="call"||p.op=="ring"),"50ms pacing 20% synthetic loss and bystander exclusion");
        Act(a,"hang");
        Act(a,"challenge");Act(b,"accept",a.id);Act(c,"watch");
        Check(Last("C","watching")?.tiles==null||Last("C","watching").tiles.Length==0,"spectator tiles");
        Check(Last("C","watching")!=null&&Last("C","board")==null,"spectator private state");
        Act(c,"play",0);Act(a,"quitgame");
        yield return new WaitForSecondsRealtime(2.6f);room.Pump();
        Act(a,"pass");Act(b,"receive",a.id,0);
        Check(Last("A","note")?.text=="Drink refused","refuse handoff");
        int actor=a.id;a.Dispose();room.Pump();a=Join("A",true);
        yield return Tick();
        Check(a.id==actor&&Last("A","bill").b==19&&boxes["A"].Any(p=>p.op=="pose"&&p.id==actor&&p.b==5&&p.c==3),"resume seat purchase and identity");
        Act(a,"stand");yield return Tick();
        Check(Last("A","bill").a==1,"bill after stand");
        Act(a,"pay");Act(a,"gift",b.id);a.Feed(new Packet("gift",b.id){seq=seq});room.Pump();
        yield return Tick();
        Check(Last("A","bill").b==18&&Last("B","bill").b==21,"duplicate gift rejected");
        var market=RoomAnchors.Points.First(p=>RoomAnchors.Market(p.Key));
        Walk(a,seats[5].Place,market.Value);Act(a,"interact",0,0,market.Key);yield return Tick();
        Check(Last("A","bill").b==17,"market purchase");
        for(int i=0;i<20;i++)Act(a,"gift",b.id);
        yield return Tick();Check(Last("A","bill").b==0&&Last("B","bill").b==38,"nonnegative balances");
        Act(b,"stand");
        var clients=new List<RoomWire>{a,b,c};
        for(int i=3;i<12;i++)clients.Add(Join("P"+i));
        Check(Join("extra").closed,"twelve player cap");
        for(int i=1;i<=10;i++){
            var client=clients[i-1];
            Walk(client,i==1?market.Value:i==2?seats[4].Place:room.spawn,RoomAnchors.Points["pc/"+i]);
            Act(client,"pc",i);
            Check(Last(client.identity,"pc")?.a==i,"reserve PC "+i);
        }
        Walk(clients[10],room.spawn,RoomAnchors.Points["pc/1"]);Act(clients[10],"pc",1);
        Check(Last("P10","note")?.text=="PC occupied","PC conflict");
        Act(a,"kick",b.id);Check(b.closed&&Join("B").closed,"kick and reject reentry");
        Debug.Log("AUTHORITY PASS");Application.Quit();
    }
}

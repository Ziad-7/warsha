using System.Collections.Generic;
using UnityEngine;

public class DominoRound {
    public List<int> hand=new List<int>(),rival=new List<int>(),chain=new List<int>();
    public int selected,wins,losses;
    public bool done,left;
    public string message;
    int passes;
    public void Deal(){
        var pool=new List<int>();for(int i=0;i<=6;i++)for(int j=i;j<=6;j++)pool.Add(i*10+j);
        hand.Clear();rival.Clear();chain.Clear();done=left=false;selected=passes=0;
        for(int i=0;i<14;i++){int k=Random.Range(0,pool.Count);(i%2==0?hand:rival).Add(pool[k]);pool.RemoveAt(k);}
        message="Block dominoes    /    Your lead";
    }
    static int Flip(int t)=>t%10*10+t/10;
    public bool Can(int t,bool atLeft){
        if(chain.Count==0)return true;
        int v=atLeft?chain[0]/10:chain[chain.Count-1]%10;
        return t%10==v||t/10==v;
    }
    public int Find(List<int> h)=>h.FindIndex(t=>Can(t,true)||Can(t,false));
    static int Total(List<int> h){int n=0;foreach(int t in h)n+=t/10+t%10;return n;}
    public bool Move(int i,bool atLeft,bool player){
        if(done)return false;
        var h=player?hand:rival;
        if(i<0){
            if(Find(h)>=0){message="You have a playable tile";return false;}
            passes++;message=player?"You pass":"Karim passes";
        }else{
            if(i>=h.Count)return false;
            int tile=h[i];
            if(!Can(tile,atLeft)){atLeft=!atLeft;if(!Can(tile,atLeft)){message="Choose a matching tile";return false;}}
            if(chain.Count>0 && (atLeft?tile%10!=chain[0]/10:tile/10!=chain[chain.Count-1]%10))tile=Flip(tile);
            if(atLeft)chain.Insert(0,tile);else chain.Add(tile);
            h.RemoveAt(i);passes=0;selected=Mathf.Min(selected,Mathf.Max(0,hand.Count-1));
            message=(player?"You":"Karim")+" played "+tile/10+" • "+tile%10;
        }
        if(h.Count==0||passes==2){
            done=true;int delta=Total(hand)-Total(rival);
            message=delta==0?"Draw":delta<0?"You win":"Karim wins";
            if(delta<0)wins++;else if(delta>0)losses++;
        }
        return true;
    }
}
public partial class Cafe {
    readonly DominoRound game=new DominoRound();
    bool domino;float reply;
    AudioClip tile;
    void TableTurn(){
        if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Escape)){if(Online)Send("quitgame");domino=false;return;}
        if(spectating)return;
        if(game.done){if(Input.GetKeyDown(KeyCode.R)){if(Online)Send("rematch");else game.Deal();}return;}
        if(reply>0){
            if(Time.time>=reply){
                game.Move(game.Find(game.rival),false,false);reply=0;audioOut.PlayOneShot(tile);
            }return;
        }
        if(Input.GetKeyDown(KeyCode.LeftArrow))game.selected=(game.selected+game.hand.Count-1)%game.hand.Count;
        if(Input.GetKeyDown(KeyCode.RightArrow))game.selected=(game.selected+1)%game.hand.Count;
        if(Input.GetKeyDown(KeyCode.Tab))game.left=!game.left;
        bool pass=Input.GetKeyDown(KeyCode.Space);
        if(Online){if(turn==me&&(pass||Input.GetKeyDown(KeyCode.Return)))Send("play",pass?-1:game.selected,null,game.left?1:0);return;}
        if((pass||Input.GetKeyDown(KeyCode.Return)) && game.Move(pass?-1:game.selected,game.left,true)){
            audioOut.PlayOneShot(tile);if(!game.done)reply=Time.time+.8f;
        }
    }
    void Pip(float x,float y,int n){
        void Dot(int col,int row)=>RectFill(x+col*8-2,y+row*8-2,5,5,ink);
        if(n%2==1)Dot(0,0);
        if(n>=2){Dot(-1,-1);Dot(1,1);}
        if(n>=4){Dot(1,-1);Dot(-1,1);}
        if(n==6){Dot(-1,0);Dot(1,0);}
    }
    void Bone(float x,float y,int t,Color c){
        RectFill(x,y+4,62,32,Color.black);RectFill(x,y,62,32,c);
        RectFill(x+30,y+3,2,26,ink);Pip(x+15,y+15,t/10);Pip(x+46,y+15,t%10);
    }
    void TableDraw(){
        var old=GUI.matrix;GUI.matrix=Canvas(650,410);
        RectFill(0,0,650,410,new Color32(99,56,32,255));RectFill(9,9,632,392,ink);
        Label(28,20,610,32,spectating?"DOMINOES   /   SPECTATOR":"DOMINOES    /    "+game.wins+" : "+game.losses+"                "+(Online?NameOf(opponent):"Karim")+"   •   "+game.rival.Count+" tiles",19,brass);
        for(int i=0;i<game.chain.Count;i++){
            int t=game.chain[i];bool back=i>=7;
            Bone(87+(back?13-i:i)*68,89+(back?44:0),back?t%10*10+t/10:t,paper);
        }
        Label(0,192,650,32,reply>0?"Karim is thinking...":game.message,18,brass,true);
        for(int i=0;i<game.hand.Count;i++){
            int t=game.hand[i];bool selected=game.selected==i;
            Bone(87+i*68,260-(selected?11:0),t,selected?brass:(game.Can(t,true)||game.Can(t,false)?paper:Color.gray));
        }
        Label(0,309,650,32,spectating?"E   Stop watching":game.done?"R    Rematch":"Left / Right   Choose       Tab   End: "+(game.left?"left":"right")+"       Enter   Play",15,paper,true);
        Label(0,351,650,27,"Space   Pass         E   Leave game",15,paper,true);GUI.matrix=old;
    }
}

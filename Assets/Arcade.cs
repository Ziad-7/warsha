using System.Collections.Generic;
using UnityEngine;

public partial class Cafe {
    float bootTime;bool chat;int terminal,playing,score,mode,lane,truck,row;
    bool lost;
    float timer;
    Vector2Int fruit,dir,next;
    readonly List<Vector2Int> snake=new List<Vector2Int>();
    public static int Station(Vector3 p) {
        if(p.x<9.72f||p.x>12.28f||p.z<.68f||p.z>8.3f)return 0;
        return (p.x<11?1:6)+Mathf.Clamp(Mathf.RoundToInt((7.5f-p.z)/1.4f),0,4);
    }
    void Boot(int app) {
        chat=false;if(app==0)bootTime=Time.time;mode=app;score=row=0;timer=0;lost=false;
        snake.Clear();
        for(int i=0;i<4;i++)snake.Add(new Vector2Int(7-i,6));
        dir=next=Vector2Int.right;fruit=new Vector2Int(11,6);
        lane=1;truck=0;
    }
    void Computer() {
        if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Escape)){if(Online)Send("pc");playing=0;Capture(true);return;}
        if(Input.GetKeyDown(KeyCode.Q)){Boot(0);return;}
        if(mode==0) {
            if(Input.GetKeyDown(KeyCode.Alpha3))chat=!chat;
            if(Input.GetKeyDown(KeyCode.Alpha1))Boot(1);
            if(Input.GetKeyDown(KeyCode.Alpha2))Boot(2);
            return;
        }
        if(Input.GetKeyDown(KeyCode.R))Boot(mode);
        if(lost)return;
        bool leftKey=Input.GetKeyDown(KeyCode.LeftArrow),rightKey=Input.GetKeyDown(KeyCode.RightArrow);
        if(mode==1) {
            if(dir.x==0 && (leftKey||rightKey)) next=leftKey?Vector2Int.left:Vector2Int.right;
            if(dir.y==0 && (Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow)))
                next=Input.GetKeyDown(KeyCode.UpArrow)?Vector2Int.down:Vector2Int.up;
        } else lane=Mathf.Clamp(lane+(rightKey?1:0)-(leftKey?1:0),0,2);
        timer+=Time.deltaTime;
        if(timer>=Mathf.Max(.055f,(mode==1?.16f:.12f)-score*.005f)){timer=0;Advance();}
    }
    void Advance(){
        if(mode==2) {
            row++;
            if(row>=10 && lane==truck) lost=true;
            else if(row>=13){row=0;score++;truck=Random.Range(0,3);}
            return;
        }
        dir=next;
        var cell=snake[0]+dir;
        if(cell!=fruit)snake.RemoveAt(snake.Count-1);
        if(cell.x<0||cell.y<0||cell.x>=20||cell.y>=13||snake.Contains(cell)){lost=true;return;}
        snake.Insert(0,cell);
        if(cell!=fruit)return;
        score++;audioOut.PlayOneShot(glass,.22f);
        if(snake.Count==260){lost=true;return;}
        do {fruit=new Vector2Int(Random.Range(0,20),Random.Range(0,13));}while(snake.Contains(fruit));
    }
    void CRT(){
        var old=GUI.matrix;
        float s=Mathf.Min(Screen.width/640f,Screen.height/500f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-640*s)/2,(Screen.height-500*s)/2,0),Quaternion.identity,Vector3.one*s);
        Color dark=new Color32(13,26,30,255),gold=new Color32(255,195,94,255),mint=new Color32(128,227,183,255),red=new Color32(247,91,65,255);
        void Box(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
        void Text(string str,int y,int size,Color color){GUI.color=color;GUI.Label(new Rect(0,y,640,40),str,new GUIStyle(GUI.skin.label){fontSize=size,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold});}
        Box(26,23,588,454,new Color32(102,97,77,255));Box(34,31,572,438,dark);
        Text("EL ABTAL     /     PC "+playing.ToString("00")+"              "+(mode==0?"2006":"SCORE   "+score),44,17,gold);
        Box(60,89,520,2,mint);
        if(mode==0){
            Box(60,94,520,265,new Color32(28,85,91,255));
            Text(chat?"LOBBY   /   local board":"NILE DESKTOP   /   "+Clock,111,17,mint);
            Text(chat?"Karim    /    Anyone up for dominoes?":"1     SNAKE",167,22,Color.white);
            Text(chat?"Mariam    /    Try the terrace.":"2     RING ROAD",219,22,gold);
            Text("3    "+(chat?"Back":"Message board"),273,17,mint);
            Text("Session    "+(int)(Time.time-bootTime)+"s       /       Arrow keys to play",365,16,Color.white);
        } else {
            Box(80,102,480,312,Color.black);
            if(mode==1){
                foreach(var v in snake)Box(81+24*v.x,103+24*v.y,22,22,v==snake[0]?gold:mint);
                Box(81+24*fruit.x,103+24*fruit.y,22,22,red);
            }else{
                for(int i=0;i<12;i++)for(int j=1;j<3;j++)Box(78+160*j,102+26*i+row%12,4,11,Color.gray);
                void Car(int l,int y,Color c){Box(140+l*160,y,40,48,c);Box(144+l*160,y+9,32,11,dark);Box(144+l*160,y+35,32,6,dark);}
                Car(lane,366,gold);Car(truck,102+row*22,red);
            }
            if(lost){Box(80,224,480,64,dark);Text(score==256&&mode==1?"YOU WIN":"GAME OVER     /     R to retry",236,23,gold);}
        }
        Text(mode==0?"E   Leave computer":"Arrows   Move       R   Retry       Q   Menu       E   Leave",420,15,mint);
        GUI.matrix=old;GUI.color=Color.white;
    }
}


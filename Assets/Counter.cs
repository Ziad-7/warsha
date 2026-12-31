using UnityEngine;
public partial class Cafe {
    static readonly Color ink=new Color32(21,46,45,255),paper=new Color32(240,222,181,255),brass=new Color32(242,179,79,255);
    static void RectFill(float x,float y,float w,float h,Color c){
        GUI.color=c; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    readonly System.Collections.Generic.Dictionary<int,GUIStyle> fonts=new System.Collections.Generic.Dictionary<int,GUIStyle>();
    void Label(float x,float y,float w,float h,string s,int size,Color c,bool center=false){
        int key=size*2+(center?1:0);
        if(!fonts.TryGetValue(key,out var style)){
            style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold,alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft};
            style.normal.textColor=Color.white;fonts[key]=style;
        }
        GUI.color=c;GUI.Label(new Rect(x,y,w,h),s,style);GUI.color=Color.white;
    }
    static Matrix4x4 Canvas(int width,int height,float limit=1.3f){
        float scale=Mathf.Min(limit,Mathf.Min((Screen.width-16f)/width,(Screen.height-16f)/height));
        return Matrix4x4.TRS(new Vector3((Screen.width-width*scale)/2,(Screen.height-height*scale)/2),Quaternion.identity,new Vector3(scale,scale,1));
    }
    readonly string[] choices={"Shai","Ahwa","Mint tea","Ahwa mazbout","Nescafe","Karkadeh","Anise","Sahlab","Fresh juice","Water","Soda"};
    readonly int[] prices={1,2,2,2,3,2,2,3,3,1,2};
    Texture2D arabic;
    int item,bill;
    bool ordering;
    float toastUntil;
    string toast;
    void Notice(string msg){toast=msg;toastUntil=Time.time+3;}
    void Buy(int i){
        if(Online){ordering=false;Send("buy",i);return;}
        item=i;drink=i==1||i==3||i==4?"Coffee":"Tea";
        remaining=3;serve=1;ordering=false;
        Route(true);
    }
    void Pay(){
        if(bill>0)Notice("Paid  "+bill+" LE    /    Shokran!");
        else Notice("All settled");
        bill=0;
    }
    void MenuInput(){
        if(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.E)){ordering=false;return;}
        if(Input.GetKeyDown(KeyCode.UpArrow))item=(item+10)%11;
        if(Input.GetKeyDown(KeyCode.DownArrow))item=(item+1)%11;
        if(Input.GetKeyDown(KeyCode.Return))Buy(item);
    }
    void DrawMenu(){
        var old=GUI.matrix;GUI.matrix=Canvas(460,528);
        RectFill(0,0,460,528,paper);RectFill(9,9,442,510,ink);RectFill(12,12,436,504,paper);
        Label(29,18,200,43,"AL HARAM",25,ink);
        GUI.color=ink;GUI.DrawTextureWithTexCoords(new Rect(78,18,350,40),arabic,new Rect(0,0,1,1f/12));GUI.color=Color.white;
        for(int i=0;i<11;i++){
            int y=71+i*36;
            if(item==i)RectFill(20,y,420,36,ink);
            var col=item==i?paper:ink;
            Label(30,y,195,36,choices[i],16,col);
            Label(193,y,60,36,prices[i]+" LE",14,col,true);
            GUI.color=col;GUI.DrawTextureWithTexCoords(new Rect(116,y,310,34),arabic,new Rect(0,(11-i)/12f,1,1f/12));GUI.color=Color.white;
        }
        Label(0,476,460,30,"Up / Down    Select       Enter    Order       M    Close",14,ink,true);
        GUI.matrix=old;
    }
}

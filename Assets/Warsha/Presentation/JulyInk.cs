using UnityEngine;
using System.Collections;
using System.IO;

public partial class Cafe {
    internal bool julyOverlay;
    Texture2D printMark;
    internal void JulyInk(){
        if(Event.current.type!=EventType.Repaint||phone==null)return;
        int oldDepth=GUI.depth;
        var old=GUI.matrix;var tint=GUI.color;
        GUI.depth=oldDepth;GUI.color=Color.white;
        if(paused){
            GUI.matrix=Canvas(590,522);
            if(panel==4&&!Online&&seat==null){
                float sc=Mathf.Min((Screen.width*.63f)/590,(Screen.height-10f)/522);
                GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width-sc*590-8,(Screen.height-sc*522)*.5f),Quaternion.identity,Vector3.one*sc);
            }
            RectFill(8,12,2,498,brass);RectFill(580,12,2,498,brass);
            for(int i=0;i<38;i++)RectFill(11+i*15,510,11,4,i%2==0?paper:brass);
            if(panel==0){
                if(!printMark)printMark=Resources.Load<Texture2D>("Room");
                GUI.color=Color.white;
                if(printMark)GUI.DrawTexture(new Rect(359,66,192,72),printMark);
                for(int i=0;i<7;i++){
                    RectFill(519,165+i*49,28,25,new Color32(11,33,32,255));
                    Label(519,164+i*49,28,25,(i+1).ToString("00"),13,brass,true);
                }
            }else if(panel==4&&!Online){
                RectFill(186,67,106,29,brass);
                Label(186,67,106,29,"CAST   "+(skin+1).ToString("00")+" / 07",14,ink,true);
                for(int i=0;i<7;i++)RectFill(195+i*50,149,47,4,i==skin?brass:new Color32(55,91,84,255));
                if(seat==null){
                    GUI.matrix=Matrix4x4.identity;
                    float x=Screen.width*.19f;
                    RectFill(x-91,Screen.height-76,182,40,ink);RectFill(x-91,Screen.height-76,182,3,brass);
                    Label(x-91,Screen.height-74,182,36,TeamCast.Names[skin].ToUpperInvariant(),19,paper,true);
                }
            }
        }else if(phone.open&&!domino){
            float s=Mathf.Min(1.5f,Mathf.Min((Screen.height-38)/529f,Screen.width/290f));
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width-284*s,(Screen.height-529*s)/2),Quaternion.identity,Vector3.one*s);
            for(int i=0;i<43;i++)RectFill(30,65+4*i,202,1,new Color(0,.11f,.035f,.069f));
            RectFill(52,509,160,2,new Color32(110,122,124,255));
            for(int i=0;i<4;i++)RectFill(108+i*13,504,8,3,Color.black);
            RectFill(21,249,222,2,new Color32(147,161,161,255));
        }else if(!domino&&!ordering&&playing==0){
            float x=Screen.width*.5f-255,y=Screen.height-64;
            var accent=terminal>0||near!=null||seat!=null?brass:paper;
            RectFill(x,y,4,36,accent);RectFill(x+506,y,4,36,accent);
            RectFill(x,y+35,510,1,brass);
            if(Screen.width>=820){
                string area=seat!=null?"TABLE   "+(System.Array.IndexOf(seats,seat)+1).ToString("00"):PlaceName(transform.position);
                RectFill(x-131,y,127,36,ink);Label(x-131,y,127,36,area,13,brass,true);
            }
        }
        GUI.matrix=old;GUI.color=tint;GUI.depth=oldDepth;
    }
    static string PlaceName(Vector3 p){
        if(p.y>12)return "ROOFTOP";
        if(p.x>16&&p.z>9)return "STAIRS";
        if(p.x< -28&&p.z>9)return "TYRE SHOP";
        if(p.x< -23&&p.z>9)return "WEST LANE";
        if(p.z>9)return p.x>2.7f&&p.x<7.2f&&p.z<12.5f?"BAKERY":"BACK LANE";
        if(p.z< -3)return "AL HARAM";
        if(p.x< -11.6f)return "GARDEN";
        if(p.x< -5)return "TERRACE";
        if(p.x>7&&p.x<15.2f&&p.z>0)return "CYBER";
        return "AHWA";
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ProofUI(){
        if(!ArtFlag("-wardrobe"))return;
        var c=Object.FindAnyObjectByType<Cafe>();
        if(c)c.StartCoroutine(c.ReviewUI());
    }
    IEnumerator ReviewUI(){
        yield return new WaitForSecondsRealtime(2);
        IEnumerator Snap(string id){
            yield return new WaitForSecondsRealtime(.55f);
            yield return new WaitForEndOfFrame();
            var pic=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            pic.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            File.WriteAllBytes(id+".png",pic.EncodeToPNG());Destroy(pic);
        }
        yield return Snap("Menu");
        panel=4;Outfit(3);yield return Snap("Gomaa");
        Outfit(5);yield return Snap("Seif");
        Pause(false);yield return Snap("Street");
        ArtFrame("LiveStreet");
        var sample=new System.Collections.Generic.List<float>();
        for(int i=0;i<180;i++){yield return null;sample.Add(Time.unscaledDeltaTime*1000);}
        sample.Sort();Debug.Log("ART live median "+sample[90]+" p95 "+sample[170]);
        phone.Toggle();yield return Snap("Phone");phone.Toggle();
        Sit(1);yield return Snap("Table");Sit(-1);
        Debug.Log("ART live wardrobe complete");Application.Quit();
    }
}

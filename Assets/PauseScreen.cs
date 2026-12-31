using UnityEngine;
public partial class Cafe {
    bool paused,title;
    int panel;
    void Pause(bool on){
        paused=on;Capture(!on);Time.timeScale=on&&!Online?0:1;panel=0;
        if(!on){
            if(title)hero.rotation=Quaternion.Euler(0,180,0);
            title=false;
            PlayerPrefs.SetFloat("mouse",sensitivity);PlayerPrefs.SetFloat("fov",view.fieldOfView);
            PlayerPrefs.SetFloat("zoom",zoom);PlayerPrefs.SetFloat("master",AudioListener.volume);PlayerPrefs.Save();
        }
    }
    void Options(){
        var old=GUI.matrix;GUI.matrix=Canvas(590,522);
        if(panel==4&&!Online&&seat==null){
            float sc=Mathf.Min((Screen.width*.63f)/590,(Screen.height-10f)/522);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width-sc*590-8,(Screen.height-sc*522)*.5f),Quaternion.identity,Vector3.one*sc);
        }
        RectFill(0,0,590,522,new Color32(13,33,34,248));RectFill(0,0,590,5,brass);
        Label(35,24,520,28,"GIZA      /      THU  06.07.06                                       "+Clock,15,brass);
        bool Button(int i,string name){
            int y=156+i*49;
            bool hover=new Rect(33,y,524,43).Contains(Event.current.mousePosition);
            RectFill(33,y,524,43,hover?brass:ink);Label(49,y,500,43,name,17,hover?ink:paper);
            return GUI.Button(new Rect(33,y,524,43),"",GUIStyle.none);
        }
        if(panel==4){PartyPanel();GUI.matrix=old;return;}
        if(panel==0){
            Label(30,58,520,78,"WARSHA",53,paper);
            if(Button(0,title?"Single player":"Resume"))Pause(false);
            if(Button(1,"Sound & camera"))panel=1;
            if(Button(2,"Controls"))panel=2;
            if(Button(3,Screen.fullScreen?"Windowed":"Fullscreen"))Screen.fullScreen=!Screen.fullScreen;
            if(Button(4,"Credits"))panel=3;
            if(Button(5,"Exit to desktop"))Application.Quit();
            if(Button(6,Online?"Room & voice":"Multiplayer   /   Host or join"))panel=4;
        }else{
            if(panel==1){
                float Slider(int i,string label,float value,float lo=0,float hi=1){
                    float y=71+i*32;
                    Label(34,y,200,28,label,15,paper);
                    return GUI.HorizontalSlider(new Rect(230,y+7,325,22),value,lo,hi);
                }
                AudioListener.volume=Slider(0,"Master",AudioListener.volume);
                for(int i=0;i<7;i++){
                    var group=(NeighborhoodAudio.Bus)i;
                    float v=NeighborhoodAudio.Level(group);
                    float w=Slider(i+1,group.ToString(),v);
                    if(w!=v)PlayerPrefs.SetFloat("volume."+group,w);
                }
                sensitivity=Slider(8,"Mouse speed",sensitivity,.4f,5);
                zoom=Slider(9,"Camera distance",zoom,1.35f,4.7f);
                view.fieldOfView=Slider(10,"Field of view",view.fieldOfView,48,90);
                if(GUI.Button(new Rect(35,426,245,28),"Frame limit   /   "+Application.targetFrameRate)){
                    Application.targetFrameRate=Application.targetFrameRate==60?90:Application.targetFrameRate==90?144:Application.targetFrameRate==144?30:60;
                    PlayerPrefs.SetInt("cap",Application.targetFrameRate);
                }
                if(GUI.Button(new Rect(304,426,242,28),"Window   /   "+Screen.width+" x "+Screen.height)){
                    int w=Screen.width>=1920?1280:Screen.width>=1600?1920:1600;
                    Screen.SetResolution(w,w*9/16,Screen.fullScreenMode);
                }
            }else{
                string[] lines=panel==2?new[]{"WASD  Walk     Shift  Run     Ctrl  Slow     Space  Jump","Mouse  Look     Wheel  Zoom     V  Switch view","P  Phone     Up / Down  Scroll     Enter  Choose","E  Sit or stand     M  Menu     F  Sip     B  Pay","G  Dominoes     T  Advance time of day","Cyber room on the right     E  Use PC","1  Snake     2  Ring Road     3  Noticeboard","Esc  Back or pause     F10  Exit"}:
                    new[]{"WARSHA     /     2006","Ziad portrait     DUST team   •   Meshy Lite","CC BY 4.0     /     Adapted for Warsha","See CREDITS.md for source details.","Local characters and simulated SMS only."};
                for(int i=0;i<lines.Length;i++)Label(36,85+i*40,528,34,lines[i],16,paper);
            }
            if(Button(6,"Back"))panel=0;
        }
        GUI.matrix=old;
    }
}

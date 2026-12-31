using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RoomAnchors {
    public static readonly Dictionary<string,Vector3> Points=new Dictionary<string,Vector3>();
    public static string Key(Transform t){
        var p=t.position;
        return t.name+"/"+Mathf.RoundToInt(p.x*100)+"/"+Mathf.RoundToInt(p.y*100)+"/"+Mathf.RoundToInt(p.z*100);
    }
    public static void Scan(){
        Points.Clear();
        int stations=0;
        foreach(var root in SceneManager.GetSceneByName("Environment").GetRootGameObjects())
        foreach(var t in root.GetComponentsInChildren<Transform>(true)){
            if(t.name!="Anchor_Interact"&&t.name!="Anchor_Activity"&&t.name!="Anchor_Door")continue;
            var p=t.position;
            string key=Key(t);
            if(t.name=="Anchor_Interact"){
                int station=Cafe.Station(p);
                if(station!=0){key="pc/"+station;stations++;}
            }
            if(!Points.TryAdd(key,p))Debug.LogError("Duplicate interaction "+key);
        }
        Debug.Log("World interactions "+Points.Count+" stations "+stations);
        for(int i=1;i<=10;i++)if(!Points.ContainsKey("pc/"+i))Debug.LogError("Missing PC "+i);
    }
    public static string Near(Vector3 p){
        string result=null;
        float best=2.25f;
        foreach(var item in Points){
            if(item.Key.StartsWith("pc/"))continue;
            float d=(item.Value-p).sqrMagnitude;
            if(d<best){best=d;result=item.Key;}
        }
        return result;
    }
    public static bool Market(string key)=>Points.TryGetValue(key,out var p)&&key.StartsWith("Anchor_Interact/")&&p.z>12&&p.x>3&&p.x<15&&p.y<1;
}

using UnityEngine;
public partial class Cafe {
    static readonly int NightId=Shader.PropertyToID("_AhwaNight");
    static readonly int CarId=Shader.PropertyToID("_AhwaCars");
    Transform taxi,sedan;
    void Sky(){
        if(!phone.open && Input.GetKeyDown(KeyCode.T))hour=hour<7?8:hour<12?15.5f:hour<17?17.85f:hour<19?21:5.4f;
        hour=(hour+Time.deltaTime/300)%24;
        float day=Mathf.SmoothStep(0,1,Mathf.InverseLerp(6.9f,4.7f,Mathf.Abs(hour-12)));
        float dusk=1-Mathf.Abs(day*2-1);
        Light sun=RenderSettings.sun;
        sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(9,48,day),36+(hour-15.5f)*8,0);
        sun.intensity=day*1.14f;
        sun.color=Color.Lerp(new Color(1,.91f,.78f),new Color(1,.53f,.28f),dusk);
        view.backgroundColor=Color.Lerp(Color.Lerp(new Color(.08f,.13f,.22f),new Color(.67f,.81f,.88f),day),new Color(.92f,.63f,.46f),dusk*.78f);
        Shader.SetGlobalFloat(NightId,1-day);
        if(!taxi){taxi=world.Find("Car_01");sedan=world.Find("Car_02");}
        Shader.SetGlobalVector(CarId,new Vector4(taxi.position.x+2,taxi.position.z,sedan.position.x-2,sedan.position.z));
    }
    void OnDisable(){Shader.SetGlobalFloat(NightId,0);Time.timeScale=1;}
}

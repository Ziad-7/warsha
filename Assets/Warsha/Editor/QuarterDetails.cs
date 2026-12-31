using UnityEngine;
using UnityEditor;
using Warsha.EnvironmentArt;
using System.Collections.Generic;

public static partial class Quarter
{
    static void DetailPass(){
        ServiceDoor();
        Lounge();
        CyberRepair();
        WestLane();
        Atmosphere();
        July();
    }

    static void ServiceDoor(){
        var source=GameObject.Find("Giza/Ahwa_01/Stucco").GetComponent<MeshFilter>();
        var original=source.sharedMesh;
        var vertices=original.vertices;
        var indices=original.triangles;
        var keep=new List<int>();
        // The rear wall is a separate cuboid within the imported stucco batch.
        bool Rear(int index){
            var v=source.transform.TransformPoint(vertices[index]);
            return v.z>=8.87f && v.z<=9.13f && v.x>=-5.001f && v.x<=7.001f;
        }
        for(int i=0;i<indices.Length;i+=3){
            if(Rear(indices[i]) && Rear(indices[i+1]) && Rear(indices[i+2]))continue;
            keep.Add(indices[i]);keep.Add(indices[i+1]);keep.Add(indices[i+2]);
        }
        if(indices.Length-keep.Count!=36)throw new System.InvalidOperationException("Review changed café wall topology");
        const string path=Root+"Environment/ServiceOpening.asset";
        var open=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!open){open=Object.Instantiate(original);AssetDatabase.CreateAsset(open,path);}
        open.triangles=keep.ToArray();
        EditorUtility.SetDirty(open);
        Begin("BreadPassage");
        var binder=root.AddComponent<ReferenceOverlay>();
        binder.original=original;binder.openWall=open;
        binder.canopy=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Canopy.mat");
        binder.movingLeaves=Motion("Canopy",1);
        Wall(-.08f,1.9f,9,9.84f,3.8f,.24f);
        Wall(6.47f,1.9f,9,1.06f,3.8f,.24f);
        Wall(5.39f,3.04f,9,1.1f,1.52f,.24f);
        foreach(float x in new[]{4.83f,5.95f})Box(x,1.15f,9.14f,.075f,2.3f,.68f,"814629");
        Box(5.39f,2.3f,9.14f,1.22f,.09f,.68f,"814629");
        Box(5.39f,.012f,9.18f,1.12f,.032f,.52f,"CDB993","Ceramic");
        Node("Anchor_Door",5.39f,0,9);
        Finish("Architecture");
        Place("BreadPassage",0,0,0,0,"Architecture");
    }
    static void Lounge(){
        Begin("SikkaSofa");
        Box(0,.24f,0,2.14f,.33f,.77f,"723C2A");
        Box(0,.69f,.318f,2.16f,.77f,.2f,"BC8662","Kilim");
        for(int j=-1;j<=1;j++){
            Box(j*.63f,.459f,-.055f,.62f,.16f,.58f,"C59576","Kilim",j*1.7f);
            Box(j*.63f,.78f,.19f,.613f,.51f,.156f,"AB7050","Kilim",j*2,"Cube",9);
            Node("Anchor_Seat",j*.63f,.545f,-.12f).localRotation=Quaternion.Euler(0,180,0);
        }
        foreach(int s in new[]{-1,1}){
            Box(s*1.024f,.5f,0,.154f,.39f,.82f,"975434");
            for(int j=-1;j<=1;j+=2)Box(s*.94f,.053f,j*.29f,.13f,.106f,.11f,"4A3020");
        }
        Box(.61f,.56f,-.19f,.24f,.016f,.13f,"91624D","Paint",13);
        Solid(0,.49f,0,2.16f,.97f,.79f);
        Finish();
        Begin("NickelTable");
        Round(0,.035f,0,.44f,.065f,"504C40");
        Round(0,.33f,0,.06f,.6f,"898781");
        Round(0,.64f,0,.67f,.052f,"A39D8B");
        Round(0,.668f,0,.635f,.012f,"C0BCA7");
        Round(.14f,.72f,0,.081f,.1f,"7A3C19");
        Round(.14f,.78f,0,.09f,.018f,"D0C4A8");
        for(int k=0;k<5;k++)Box(-.12f,.68f+k*.003f,.12f-k*.036f,.083f,.005f,.116f,k%2==0?"EADFC2":"833228","Paint",k*11);
        Solid(0,.34f,0,.58f,.68f,.58f);Node("Anchor_Interact",0,0,-.65f);
        Finish();
        Place("SikkaSofa",-8.9f,0,15.33f);
        Place("NickelTable",-8.94f,0,14.35f);
        Place("ReedScreen",-10.28f,0,14.8f,90,"Architecture");
        Place("BaladiPlanter",-7.33f,0,15.19f);
        Place("NickelTable",5.63f,0,2.97f);
        Begin("WallFan");
        Box(0,.02f,.12f,.15f,.41f,.19f,"455957");
        for(int j=0;j<24;j++){
            float a=j*Mathf.PI/12;
            Box(Mathf.Cos(a)*.32f,Mathf.Sin(a)*.32f,0,.017f,.09f,.08f,"9A9E87","Paint",0,"Cube",0,j*15);
            if(j%2==0)Box(Mathf.Cos(a)*.16f,Mathf.Sin(a)*.16f,-.057f,.32f,.012f,.015f,"C8C8AA","Paint",0,"Cube",0,j*15);
        }
        Box(0,0,-.073f,.072f,.06f,.072f,"BEB599","Paint",0,"Cylinder",90);
        Finish();
        Begin("Rotor");
        for(int j=0;j<3;j++)Box(.145f*Mathf.Cos(j*2.094f),.145f*Mathf.Sin(j*2.094f),0,.272f,.105f,.027f,"61847F","Paint",0,"Cube",0,j*120);
        root.AddComponent<LaneRoutine>().action=LaneRoutine.Action.Spin;
        Finish();
        Place("WallFan",6.67f,2.65f,2,90);
        Place("Rotor",6.67f,2.65f,2,90);
    }

    static void CyberRepair(){
        Begin("RepairBench");
        Box(0,.79f,0,1.96f,.072f,.59f,"C69573","Timber");
        for(int s=-1;s<=1;s+=2)Box(s*.91f,.39f,0,.065f,.78f,.56f,"865839");
        Solid(0,.41f,0,1.96f,.82f,.58f);
        Box(-.61f,1.115f,0,.54f,.55f,.25f,"BEBAA6");
        Box(-.61f,1.12f,.13f,.46f,.5f,.025f,"24483D");
        for(int i=0;i<6;i++)Box(-.76f+i*.05f,1.23f,.152f,.023f,.19f,.025f,i%2==0?"B09B64":"393733");
        for(int i=0;i<4;i++)Box(-.59f,1+i*.049f,.152f,.34f,.023f,.025f,"AAAE9E");
        Box(.38f,.842f,0,.98f,.023f,.46f,"40586A");
        for(int i=0;i<4;i++){
            Box(.1f+i*.086f,.87f,.03f,.024f,.02f,.29f,"B5B4A5");
            Box(.1f+i*.086f,.875f,.14f,.046f,.042f,.115f,i%2==0?"DB8034":"973020");
            Box(.623f,.876f+i*.035f,.04f,.288f,.032f,.23f,i==3?"879493":"5F5B56","Paint",4*i);
        }
        for(int i=0;i<6;i++){
            float x=-.3f+i*.1f;
            Box(x,.45f,.02f,.017f,.7f,.018f,i%2==0?"293D52":"413F38","Paint",0,"Cube",0,i*6-15);
        }
        Node("Anchor_Activity",0,0,.68f);
        Finish();
        Place("RepairBench",8.32f,0,.59f);
        Begin("ColdDrinks");
        Box(-.5f,.83f,0,.72f,1.66f,.54f,"7C2623");
        Box(-.5f,.84f,.28f,.63f,1.38f,.042f,"293C45");
        Box(-.5f,1.56f,.3f,.65f,.074f,.045f,"BEE4EA","Glow");
        for(int j=0;j<4;j++){
            float y=.27f+j*.3f;
            Box(-.5f,y,.36f,.64f,.031f,.17f,"C6BEAC");
            for(int k=0;k<5;k++){
                float x=-.735f+k*.117f;
                Round(x,y+.126f,.365f,.084f,.214f,j%2==0?"236E50":"B47224");
                Round(x,y+.24f,.365f,.06f,.038f,"C9D7CC");
            }
            Box(.43f,y,-.03f,1,.054f,.41f,"AE804B");
            for(int k=0;k<5;k++){
                float x=.063f+k*.18f;
                Box(x,y+.15f,0,.17f,.24f,.1f,k%2==0?"CC8731":j%2==0?"AF342B":"507447","Paint",k*2,"Cube",-6);
                Box(x,y+.15f,.062f,.132f,.049f,.018f,"F7D98A");
            }
        }
        foreach(float x in new[]{-.05f,.93f})Box(x,.74f,-.074f,.046f,1.48f,.34f,"7D593A");
        Solid(0,.83f,.07f,1.92f,1.66f,.73f);
        Finish();
        Place("ColdDrinks",13.82f,0,.55f);
        Begin("Clock");
        Box(0,0,0,.32f,.061f,.32f,"46433B","Paint",0,"Cylinder",90);
        Box(0,0,-.035f,.285f,.02f,.285f,"E5DDCA","Paint",0,"Cylinder",90);
        for(int i=0;i<12;i++)Box(.238f*Mathf.Cos(i*.5236f),.238f*Mathf.Sin(i*.5236f),-.055f,.04f,.014f,.012f,"322C21","Paint",0,"Cube",0,i*30);
        Box(-.069f,.04f,-.065f,.17f,.022f,.02f,"232323","Paint",0,"Cube",0,-30);
        Box(.05f,.083f,-.07f,.018f,.215f,.017f,"973026","Paint",0,"Cube",0,-30);
        Finish();
        Place("Clock",9,2.15f,.37f,0);
    }
}


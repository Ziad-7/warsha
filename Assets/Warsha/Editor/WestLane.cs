using UnityEngine;

public static partial class Quarter
{
    static void WestLane(){
        Begin("CourtyardFlat");
        Wall(0,1.57f,0,4.65f,3.14f,.15f);
        Wall(0,3.19f,1.92f,4.84f,.18f,4);
        for(int i=-1;i<=1;i+=2)Wall(i*2.26f,1.56f,1.86f,.14f,3.12f,3.8f);
        Wall(-2,1.56f,3.72f,.47f,3.12f,.14f);
        Wall(.85f,.47f,3.72f,3,.94f,.14f);
        Wall(.85f,2.71f,3.72f,3,.87f,.14f);
        Wall(-1.2f,2.72f,3.72f,1.27f,.84f,.14f);
        for(int i=0;i<3;i++)Wall(-.59f+i*1.39f,1.59f,3.72f,.14f,1.41f,.16f);
        Solid(.83f,1.64f,3.72f,2.89f,1.42f,.06f);
        Box(.8f,1.64f,3.62f,2.78f,1.39f,.035f,"D09568","Kilim");
        for(int j=0;j<7;j++)Box(.8f,1.04f+j*.188f,3.83f,2.8f,.028f,.037f,"524A40");
        Box(-1.74f,1.18f,3.18f,.1f,2.26f,1.09f,"825038","Timber");
        Solid(-1.74f,1.18f,3.18f,.1f,2.26f,1.09f);
        Box(0,.048f,1.86f,4.45f,.086f,3.78f,"EDD2B4","Ceramic");
        Solid(0,.048f,1.86f,4.45f,.086f,3.78f);
        Box(.43f,.107f,2,2.31f,.021f,1.51f,"DD9F77","Kilim");
        Box(.58f,.42f,3.29f,1.59f,.68f,.48f,"A5754D","Timber");
        Solid(.58f,.42f,3.29f,1.59f,.68f,.48f);
        Box(.61f,1.13f,3.31f,.89f,.72f,.53f,"39332F");
        Box(.61f,1.14f,3.04f,.73f,.58f,.028f,"445451");
        for(int i=-1;i<=1;i+=2)Box(.61f+i*.14f,1.68f,3.33f,.017f,.54f,.017f,"A8A292","Paint",0,"Cube",0,-i*32);
        Node("Anchor_Door",-1.18f,.1f,3.7f);
        Finish("Architecture");
        Place("CourtyardFlat",-25.8f,0,9.45f,0,"Architecture");
        Place("SikkaSofa",-25.25f,.092f,10.03f,180);
        Place("NickelTable",-25.27f,.111f,11.15f);
        Place("BaladiPlanter",-26.14f,0,13.57f);
        Place("Tube",-25.75f,3,11.3f);
        Begin("TyreWorkshop");
        Wall(0,1.5f,0,3.29f,3,.12f);
        Wall(-1.6f,1.5f,1.7f,.13f,3,3.45f);
        Wall(0,3.04f,1.74f,3.38f,.17f,3.61f);
        Box(0,2.57f,3.38f,3.28f,.78f,.092f,"488277","Shutter");
        Box(-.25f,.49f,.44f,2.37f,.95f,.73f,"99724C","Timber");
        Solid(-.25f,.49f,.44f,2.37f,.95f,.73f);
        for(int j=0;j<8;j++){
            float x=-1.2f+.26f*j;
            Box(x,1.68f,.115f,.04f,.46f,.035f,"B6ADA1");
            Box(x,1.49f,.125f,.068f,.17f,.042f,j%2==0?"C04830":"534835");
            Box(x,1.91f,.116f,.13f,.06f,.078f,"9E9A88");
        }
        for(int i=0;i<5;i++){
            Round(1.03f,.12f+.22f*i,2.73f,.78f,.214f,"282B2C");
            Round(1.03f,.231f+.22f*i,2.73f,.44f,.014f,"131514");
        }
        Solid(1.03f,.55f,2.73f,.77f,1.1f,.77f);
        Round(-1.08f,.54f,1.46f,.48f,1.08f,"9F4025");
        Round(-1.08f,1.14f,1.46f,.12f,.14f,"675E56");
        Solid(-1.08f,.56f,1.46f,.48f,1.12f,.48f);
        Node("Anchor_Activity",0,0,1.35f);
        Finish("Architecture");
        Place("TyreWorkshop",-29.9f,0,9.45f,0,"Architecture");
        Place("Tube",-29.9f,2.89f,11.45f);
        Place("TeaStool",-28.87f,0,10.82f);
        Sound("Compressor",new Vector3(-30.72f,.84f,10.94f),.25f,1,6);
    }
}

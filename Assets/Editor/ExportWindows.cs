using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class ExportWindows {
    public static void Make(){
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.resizableWindow=true;
        var result=BuildPipeline.BuildPlayer(new[]{"Assets/Ahwa2006.unity"},"BuildPhase2/Warsha.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception(result.summary.result.ToString());
    }
}


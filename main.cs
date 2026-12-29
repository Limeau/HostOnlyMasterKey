using BepInEx;
using HarmonyLib;
using UnityEngine;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime;
using InnerNet;
using Unity.Services.Analytics.Internal;

namespace HostOnlyMasterKey;

[BepInPlugin("com.Limeau.HostOnlyMasterKey", "HostOnlyMasterKey", "1.0.0")]
[BepInProcess("Among Us.exe")]
public class Main : BasePlugin
{
    public static Main Instance;
    public static ManualLogSource Logger;
    public Harmony harmony = new Harmony("com.Limeau.HostOnlyMasterKey");
        
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("HostOnlyMasterKey");
        
        Logger.LogInfo($"{Application.version} Among Us Version");        
        harmony.PatchAll();
    }
}

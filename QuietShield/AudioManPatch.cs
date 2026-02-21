using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

[assembly: AssemblyTitle("Quiet Shield")]
[assembly: AssemblyDescription("Reduce or silence the shield hum")]
[assembly: AssemblyCompany("Myrcutio")]
[assembly: AssemblyProduct("QuietShield")]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]

namespace QuietShield
{
    [BepInPlugin("mod.myrcutio.quietshield", "Quiet Shield", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            var _harmony = new Harmony("mod.myrcutio.quietshield");
            _harmony.PatchAll();
        }
    }
    
    [HarmonyPatch(typeof(AudioMan), "Awake")]
    public class AudioManConstructorPatch
    {
        [HarmonyPrefix]
        public static void Prefix(AudioMan __instance)
        {
            __instance.m_enableShieldDomeHum = false;
        }
    }

    [HarmonyPatch(typeof(AudioSource))]
    public class AudioSourcePatch
    {
        private const string ShieldGenPrefix = "sfx_shieldgenerator";
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(AudioSource), "Play");
        }

        [HarmonyPrefix]
        public static bool Prefix(AudioSource __instance)
        {
            if (__instance != null && __instance.gameObject.name.StartsWith(ShieldGenPrefix))
            {
                __instance.volume = 0.0f;
                return false;
            }

            return true;
        }
    }
}
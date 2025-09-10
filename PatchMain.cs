using HarmonyLib;
using JetBrains.Annotations;
using System.Reflection;
using Verse;

namespace BDsInstantNoodle
{
    [UsedImplicitly]
    [StaticConstructorOnStartup]
    public class PatchMain
    {
        static PatchMain()
        {
            var instance = new Harmony("BDsInstantNoodle_HarmonyPatch");
            instance.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}

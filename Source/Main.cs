using Verse;
using HarmonyLib;
using RimWorld;

namespace ConstructCaptureCubes
{
    [StaticConstructorOnStartup]
    public static class Start
    {
        static Start()
        {
            new Harmony("ANNOProfi.ConstructCaptureCubes").PatchAll();
            ModLog.Log("Construct Capture Cubes loaded successfully!");
        }
    }

}

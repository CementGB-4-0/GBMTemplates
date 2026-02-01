using GBMTemplates.BaseML;
using MelonLoader;

[assembly: MelonInfo(typeof(Entrypoint), MyModInfo.Name, MyModInfo.Version, MyModInfo.Author)]
[assembly: MelonGame("Boneloaf", "Gang Beasts")]

namespace GBMTemplates.BaseML;

public class Entrypoint : MelonMod
{
    // Static mod accessors for easy cross-class usage
    internal static HarmonyLib.Harmony StaticHarmonyInstance => Melon<Entrypoint>.Instance.HarmonyInstance;
    internal static MelonLogger.Instance Logger => Melon<Entrypoint>.Logger;
    
    public override void OnInitializeMelon()
    {
        Logger.Msg(System.ConsoleColor.Green, $"{MyModInfo.Name} v{MyModInfo.Version} initialized!");
        // HarmonyInstance.PatchAll(); // Not needed by default since MelonLoader typically handles patches automatically
    }
}

using System;
using BattleTech.Framework;

namespace JwTweaks.Patches;

[HarmonyPatch(typeof(ContractOverride), "CopyContractTypeData")]
public static class ContractOverride_CopyContractTypeData {
    
    public static bool Prepare() => JTCore.settings.FixTravelContracts;
    
    static void Postfix(ContractOverride __instance, ContractOverride ovr) {
        try
        {
            __instance.ID = ovr.ID;
        }
        catch (Exception e) {
            JTCore.modLog.Error?.Write(e);
        }
    }
}
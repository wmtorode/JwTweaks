using System;
using System.Collections.Generic;
using BattleTech;
using HBS.Util;
using JwTweaks.Features;

namespace JwTweaks.Patches;

[HarmonyPatch(typeof(Variant), "Load")]
public static class Variant_Load
{
    
    private static Dictionary<string, Type> _variantTypes = new Dictionary<string, Type>()
    {
        {"System.Boolean", Variant.boolType},
        {"System.Int32", Variant.intType},
        {"System.Single", Variant.floatType},
        {"System.String", Variant.stringType}
    };
    
    private const string _qualifiedName = ", Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null";
        
    public static bool Prepare() => JTCore.settings.SaveLoadPerformanceEnhancements;

    public static void Prefix(ref bool __runOriginal, Variant __instance, SerializationStream stream)
    {
        if (!__runOriginal)
        {
            return;
        }
        
        __runOriginal = false;
        
        __instance.typeString = stream.GetString();
        // calling into mono to get the type is slow, and 95% of stats are bool, int, float or strings
        // with the remaining few being enums, so only call into mono for those
        // GetType only works without the full qualified name if the type is in the same assembly, which this is not
        __instance.type = _variantTypes.TryGetValue(__instance.typeString, out var type) ? type :
            Type.GetType(__instance.typeString + _qualifiedName);
        
        if (__instance.CheckType(Variant.boolType))
            __instance.objVal = (object) stream.GetBool();
        else if (__instance.CheckType(Variant.intType))
            __instance.objVal = (object) stream.GetInt();
        else if (__instance.CheckType(Variant.floatType))
            __instance.objVal = (object) stream.GetFloat();
        else if (__instance.CheckType(Variant.stringType))
            __instance.objVal = (object) stream.GetString();
        else
            __instance.objVal = __instance.type.IsEnum ? Enum.Parse(__instance.type, stream.GetString()) : throw new ArgumentException("Variant " + __instance.statName + " could not save generic object of type " + __instance.type.ToString());

        
    }
}
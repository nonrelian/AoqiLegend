using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class SpiritDatabase
{
    private const string SpiritNamespace = "AoqiLegend.Spirits";

    private static readonly Dictionary<long, Spirit> spirits = new Dictionary<long, Spirit>();

    static SpiritDatabase()
    {
        RegisterAllSpirits();
    }

    private static void RegisterAllSpirits()
    {
        Type baseType = typeof(Spirit);
        Assembly assembly = baseType.Assembly;

        foreach (Type type in assembly.GetTypes())
        {
            if (type.IsAbstract)
            {
                continue;
            }

            if (!baseType.IsAssignableFrom(type))
            {
                continue;
            }

            if (type.Namespace != SpiritNamespace)
            {
                continue;
            }

            Spirit spirit = Activator.CreateInstance(type) as Spirit;

            if (spirit == null)
            {
                continue;
            }

            Register(spirit);
        }
    }

    private static void Register(Spirit spirit)
    {
        if (spirits.ContainsKey(spirit.SpeciesId))
        {
            Debug.LogError("Duplicate spirit speciesId: " + spirit.SpeciesId);
            return;
        }

        spirits.Add(spirit.SpeciesId, spirit);
    }

    public static Spirit GetSpirit(long speciesId)
    {
        if (spirits.TryGetValue(speciesId, out Spirit spirit))
        {
            return spirit;
        }

        Debug.LogError("Cannot find spirit template, speciesId: " + speciesId);
        return null;
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Prefabs;
using HarmonyLib;

namespace GPTSearsDiningFixedPlacement
{
    // Native prefab aliases preserve saved instances when the same authored
    // building moves from the retired Paradox items to this combined package.
    internal static class BundleIdentity
    {
        static string packagePath;
        static readonly string[] legacyHashes = BuildLegacyHashes();
        static string[] BuildLegacyHashes()
        {
            var hashes = new HashSet<string>(StringComparer.Ordinal);
            foreach (int id in new[] {170634, 171549})
            {
                Hash128 current = default;
                current.Calculate(id.ToString(System.Globalization.CultureInfo.InvariantCulture));
                hashes.Add(current.ToString());
                Hash128 legacy = default;
                legacy.Calculate(in id);
                hashes.Add(legacy.ToString());
            }
            var result = new string[hashes.Count];hashes.CopyTo(result);
            Array.Sort(result,StringComparer.Ordinal);return result;
        }
        internal static void Install(Harmony harmony)
        {
            foreach (var asset in AssetDatabase.global.GetAssets(SearchFilter<ExecutableAsset>.ByCondition(x => x.name == "GPTSearsDiningFixedPlacement")))
            {
                if (asset.assembly != typeof(Mod).Assembly) continue;
                // A loose development assembly must not add aliases to any
                // unrelated asset sharing its directory.
                if (!string.Equals(Path.GetExtension(asset.path), ".cok", StringComparison.OrdinalIgnoreCase)) continue;
                string candidate = Path.GetFullPath(asset.path);
                if (packagePath != null && !string.Equals(packagePath,candidate,StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("More than one executing Sears bundle was found.");
                packagePath = candidate;
            }
            if (packagePath == null)
                throw new InvalidOperationException("The combined Sears runtime must load from its own COK package.");
            var register = AccessTools.Method(typeof(PrefabSystem), nameof(PrefabSystem.AddPrefab),
                new[] {typeof(PrefabBase),typeof(string),typeof(PrefabBase),typeof(ComponentBase)});
            if (register == null) throw new MissingMethodException("Reviewed native prefab registration method is unavailable.");
            harmony.Patch(register,
                prefix: new HarmonyMethod(typeof(BundleIdentity).GetMethod(nameof(BeforeAddPrefab),BindingFlags.NonPublic|BindingFlags.Static)));
            Mod.Log.Info("Registered native saved-prefab compatibility for the combined Sears package.");
        }
        static void BeforeAddPrefab(PrefabBase prefab)
        {
            if (prefab?.asset == null || !string.Equals(Path.GetFullPath(prefab.asset.path),packagePath,StringComparison.OrdinalIgnoreCase)) return;
            var aliases = prefab.AddOrGetComponent<ObsoleteIdentifiers>();
            var result = new List<PrefabIdentifierInfo>(aliases.m_PrefabIdentifiers ?? Array.Empty<PrefabIdentifierInfo>());
            string type = prefab.GetType().Name;
            var current = new PrefabID(prefab);
            Add(result,type,prefab.name,prefab.asset.id.guid.ToString(),current);
            foreach (string hash in legacyHashes) Add(result,type,prefab.name,hash,current);
            aliases.m_PrefabIdentifiers = result.ToArray();
        }
        static void Add(List<PrefabIdentifierInfo> aliases,string type,string name,string hash,PrefabID current)
        {
            var candidate = new PrefabIdentifierInfo {m_Type=type,m_Name=name,m_Hash=hash};
            if (candidate.GetPrefabID().Equals(current)) return;
            foreach (var alias in aliases)
                if (alias != null && alias.m_Type == type && alias.m_Name == name && alias.m_Hash == hash) return;
            aliases.Add(candidate);
        }
    }
}

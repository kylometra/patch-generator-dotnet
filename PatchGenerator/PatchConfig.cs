using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PatchGenerator;

public struct PatchSettings
{
    public bool Enabled;
}

// PPU hash:
//    Patch name:
//      Game name:
//        TitleID:
//          Game version:
//            PatchSettings
public class PatchConfig : Dictionary<string, PatchConfig.PatchNames>
{
    public class PatchNames : Dictionary<string, GameNames> { }
    public class GameNames : Dictionary<string, Titles> { }
    public class Titles : Dictionary<string, Versions> { }
    public class Versions : Dictionary<string, PatchSettings> { }
    
    public void AddPatch
    (
        string ppuHash,
        string patchName,
        string gameName,
        string titleId,
        string gameVersion,
        PatchSettings settings
    )
    {
        TryAdd(ppuHash, new());
        this[ppuHash].TryAdd(patchName, new());
        this[ppuHash][patchName].TryAdd(gameName, new());
        this[ppuHash][patchName][gameName].TryAdd(titleId, new());
        this[ppuHash][patchName][gameName][titleId].TryAdd(gameVersion, settings);
    }

    // `settings` will be applied to all patches added
    public void AddAllPatchesFromPatchFile(PatchFile patchFile, PatchSettings settings)
    {
        foreach (var (ppuHash, patchNames) in patchFile.Patches)
        {
            TryAdd(ppuHash, new());
            foreach (var (patchName, patchData) in patchNames)
            {
                this[ppuHash].TryAdd(patchName, new());
                foreach (var (gameName, titleIds) in patchData.Games)
                {
                    this[ppuHash][patchName].TryAdd(gameName, new());
                    foreach (var (titleId, versions) in titleIds)
                    {
                        this[ppuHash][patchName][gameName].TryAdd(titleId, new());
                        foreach (var gameVersion in versions)
                        {
                            this[ppuHash][patchName][gameName][titleId].TryAdd(gameVersion, settings);
                        }
                    }
                }
            }
        }
    }

    public static PatchConfig From(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .Build();

        return deserializer.Deserialize<PatchConfig>(yaml);
    }

    public void WriteTo(Stream output)
    {
        using var sw = new StreamWriter(output);
        var serializer = new SerializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .DisableAliases()
            .Build();

        string yaml = serializer.Serialize(this, typeof(PatchConfig));
        sw.Write(yaml);
    }

    public void Save(string outputPath)
    {
        using var output = File.Create(outputPath);
        WriteTo(output);
    }
}
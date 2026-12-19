using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PatchGenerator;

public struct PatchworkGameConfig
{
    public struct GameOffsets
    {
        public uint UserAgent;
        public uint HttpUrl;
        public uint HttpsUrl;
        public uint DigestKey;
        public uint? LiveUrl;
        public uint? PresenceUrl;
        public uint? ResourceCheck;
        public uint? JoinKey;
    }
    
    public string Name;
    public string PpuHash;
    public string[] TitleIds;
    public string[] Versions;
    public string UserAgent;
    public GameOffsets Offsets;
    public PatchworkPatchConfig[] Patches;

    public static PatchworkGameConfig From(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();
        return deserializer.Deserialize<PatchworkGameConfig>(yaml);
    }
}
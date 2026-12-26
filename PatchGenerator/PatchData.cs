using System.Globalization;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace PatchGenerator;

public struct PatchData : IYamlConvertible
{
    // Game name:
    //   Title id: [versions]
    public Dictionary<string, Dictionary<string, string[]>> Games;
    
    public string Author;
    
    public string Notes;
    
    public double PatchVersion;
    
    public PatchEntry[] Patch;

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotImplementedException();
    }

    public void Write(IEmitter emitter, ObjectSerializer serialize)
    {
        emitter.Emit(new MappingStart(AnchorName.Empty, TagName.Empty, false, MappingStyle.Block));
        
        emitter.Emit(new Scalar("Games"));
        emitter.Emit(new MappingStart(AnchorName.Empty, TagName.Empty, false, MappingStyle.Block));
        foreach (var game in Games)
        {
            emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty, game.Key, ScalarStyle.DoubleQuoted, true, false));
            emitter.Emit(new MappingStart(AnchorName.Empty, TagName.Empty, false, MappingStyle.Block));
            foreach (var titleid in game.Value)
            {
                emitter.Emit(new Scalar(titleid.Key));
                emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
                foreach (string version in titleid.Value)
                {
                    emitter.Emit(new Scalar(version));
                }
                emitter.Emit(new SequenceEnd());
            }
            emitter.Emit(new MappingEnd());
        }
        emitter.Emit(new MappingEnd());
        
        emitter.Emit(new Scalar("Author"));
        emitter.Emit(new Scalar(Author));
        
        emitter.Emit(new Scalar("Notes"));
        emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty, Notes, ScalarStyle.Literal, true, false));
        
        emitter.Emit(new Scalar("Patch Version"));
        emitter.Emit(new Scalar(PatchVersion.ToString("F1", CultureInfo.InvariantCulture)));
        
        emitter.Emit(new Scalar("Patch"));
        serialize(Patch);
        
        emitter.Emit(new MappingEnd());
    }
}
using System.Globalization;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace PatchGenerator;

public struct PatchData : IYamlConvertible
{
    public AnchorName Games;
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
        emitter.Emit(new AnchorAlias(Games));
        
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
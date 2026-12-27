using System.Globalization;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace PatchGenerator;

public abstract record PatchEntry : IYamlConvertible
{
    public virtual void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotImplementedException();
    }

    public virtual void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        throw new NotImplementedException();
    }
}

public record BE32PatchEntry(uint address, uint value) : PatchEntry
{
    // - [be32, 0x003ab70c, 0x5720063e]
    public override void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
        emitter.Emit(new Scalar("be32"));
        emitter.Emit(new Scalar("0x"+address.ToString("x8", CultureInfo.InvariantCulture)));
        emitter.Emit(new Scalar("0x"+value.ToString("x8", CultureInfo.InvariantCulture)));
        emitter.Emit(new SequenceEnd());
    }
}

public record CUtf8PatchEntry(uint address, string value) : PatchEntry
{
    // - [cutf8, 0x0079fda0, "PatchworkLBP1 2.0 NK"]
    public override void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
        emitter.Emit(new Scalar("cutf8"));
        emitter.Emit(new Scalar("0x"+address.ToString("x8", CultureInfo.InvariantCulture)));
        emitter.Emit(new Scalar(
            AnchorName.Empty, TagName.Empty, value, 
            ScalarStyle.DoubleQuoted, true, false
        ));
        emitter.Emit(new SequenceEnd());
    }
}

public record CAllocPatchEntry(uint address, int length) : PatchEntry
{
    // - [calloc, 0x00081bc8, 8]
    public override void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
        emitter.Emit(new Scalar("calloc"));
        emitter.Emit(new Scalar("0x"+address.ToString("x8", CultureInfo.InvariantCulture)));
        emitter.Emit(new Scalar(length.ToString("D", CultureInfo.InvariantCulture)));
        emitter.Emit(new SequenceEnd());
    }
}

public record LoadPatchEntry(AnchorName anchor) : PatchEntry
{
    // - [load, *lbp1_patchwork_combined_patch]
    public override void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
    {
        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, false, SequenceStyle.Flow));
        emitter.Emit(new Scalar("load"));
        emitter.Emit(new AnchorAlias(anchor));
        emitter.Emit(new SequenceEnd());
    }
}
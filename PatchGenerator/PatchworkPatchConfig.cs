namespace PatchGenerator;

public struct PatchworkPatchConfig
{
    public string Symbol;
    public uint Offset;
    public uint Length;
    public PatchworkPatchType Type;
}
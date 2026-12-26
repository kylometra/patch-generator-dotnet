using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ELFSharp.ELF.Sections;

namespace PatchGenerator;

internal static class PatchHelpers
{
    private const uint baMask = 0x48000002;
    
    internal static void AddBE32Patch(this List<PatchEntry> patchEntries, uint? address, uint? value)
    {
        if (!address.HasValue) return;
        if (!value.HasValue) return;
        patchEntries.Add(new PatchEntry(PatchType.BE32, address.Value, "0x"+value.Value.ToString("x8", CultureInfo.InvariantCulture)));
    }
    
    internal static void AddCUtf8Patch(this List<PatchEntry> patchEntries, uint? address, string? value)
    {
        if (!address.HasValue) return;
        if (value is null) return;
        patchEntries.Add(new PatchEntry(PatchType.CUtf8, address.Value, value));
    }
    
    internal static void AddCAllocPatch(this List<PatchEntry> patchEntries, uint address, int length)
    {
        patchEntries.Add(new PatchEntry(PatchType.CAlloc, address, length.ToString("D", CultureInfo.InvariantCulture)));
    }
    
    internal static byte[] GetHook(int hookOffset, byte[] pText)
    {
        List<byte> outBuf = [];
        
        bool baFound = false;
        for (int i = 0 ;; i += 4)
        {
            byte[] insBuf = new byte[4];
            pText.AsSpan(hookOffset + i, 4).CopyTo(insBuf);
            outBuf.AddRange(insBuf);

            uint instruction = BinaryPrimitives.ReadUInt32BigEndian(insBuf);

            // if the last bit is 1 it's a linked branch
            if ((instruction & baMask) != baMask || (insBuf[3] & 1) == 1) continue;
            
            if (baFound) return outBuf.ToArray(); // on the second BA, write out the data
            baFound = true;
        }
    }
    
    internal static void AddCombinedPatch
    (
        this Dictionary<string, PatchData> gamePatches,
        PatchworkGameConfig game,
        PatchworkJoinKeyConfig joinKey,
        Dictionary<string, SymbolEntry<ulong>> symbols,
        byte[] pText
    )
    {
        var patchEntries = new List<PatchEntry>();
        string userAgent = game.UserAgent;
        
        // Add join key patch
        if (joinKey.EnableJoinKey)
        {
            byte[] rawJoinKeyHash = string.IsNullOrEmpty(joinKey.JoinKey) 
                ? RandomNumberGenerator.GetBytes(16)
                : SHA256.HashData(Encoding.UTF8.GetBytes(joinKey.JoinKey));
            // ^ the sizes of these are different but only the top half of the hash is used so it's okay

            for (int i = 0; i < 4; i++)
            {
                patchEntries.AddBE32Patch(
                    game.Offsets.JoinKey+(uint)(i*4),
                    BinaryPrimitives.ReadUInt32BigEndian(rawJoinKeyHash.AsSpan(i*4, 4))
                );
            }
        }
        else
        {
            userAgent += " NK";
        }
        
        // Add user agent patch
        patchEntries.AddCUtf8Patch(game.Offsets.UserAgent, userAgent);
        
        foreach (var patch in game.Patches)
        {
            Console.WriteLine($"Creating {patch.Symbol} patch for {game.Name}");
            if (!symbols.TryGetValue(patch.Symbol, out var symbol)) throw new InvalidDataException($"{patch.Symbol} not found in PRX");
            
            byte[] gameHook;
            switch (patch.Type)
            {
                case PatchworkPatchType.Overwrite:
                    if (patch.Length <= 0) throw new InvalidDataException("Patch length cannot be zero for an overwrite");

                    gameHook = new byte[patch.Length*4];
                    pText.AsSpan((int)symbol.Value, gameHook.Length).CopyTo(gameHook);

                    for (int i = 0; i < patch.Length; i++)
                    {
                        patchEntries.AddBE32Patch(
                            patch.Offset+(uint)(i*4),
                            BinaryPrimitives.ReadUInt32BigEndian(gameHook.AsSpan(i*4, 4))
                        );
                    }

                    break;
                case PatchworkPatchType.Hook:
                    if (patch.Length != 0)
                    {
                        gameHook = new byte[patch.Length*4];
                        pText.AsSpan((int)patch.Offset, gameHook.Length).CopyTo(gameHook);
                    }
                    else
                    {
                        gameHook = GetHook((int)symbol.Value, pText);
                    }

                    patchEntries.AddCAllocPatch(patch.Offset, gameHook.Length/4);
                    for (int i = 0; i < gameHook.Length/4; i++)
                    {
                        patchEntries.AddBE32Patch(
                            0, BinaryPrimitives.ReadUInt32BigEndian(gameHook.AsSpan(i*4, 4))
                        );
                    }
                    break;
            }
        }
        gamePatches.Add("Patchwork Combined Patch", new PatchData
        {
            Games = new Dictionary<string, Dictionary<string, string[]>>
            {{
                game.Name, 
                game.TitleIds.ToDictionary(k => k, _ => game.Versions)
            }},
            Author = "HugeSpaceship contributors",
            Notes = "Combined patch from Patchwork sources",
            PatchVersion = 1.0,
            Patch = patchEntries.ToArray()
        });
    }
    
    internal static void AddServerPatch
    (
        this Dictionary<string, PatchData> gamePatches,
        PatchworkGameConfig game,
        PatchworkServer server
    )
    {
        var patchEntries = new List<PatchEntry>();

        Console.WriteLine($"Creating {server.Name} patch for {game.Name}");

        patchEntries.AddCUtf8Patch(game.Offsets.HttpUrl, server.PrimaryUrl);
        patchEntries.AddCUtf8Patch(game.Offsets.HttpsUrl, server.HttpsUrl ?? server.PrimaryUrl);
        patchEntries.AddCUtf8Patch(game.Offsets.LiveUrl, server.PrimaryUrl);
        patchEntries.AddCUtf8Patch(game.Offsets.PresenceUrl, server.PrimaryUrl);
        patchEntries.AddCUtf8Patch(game.Offsets.DigestKey, server.CustomDigest);
        gamePatches.Add($"{server.Name} Custom Server", new PatchData
        {
            Games = new Dictionary<string, Dictionary<string, string[]>>
            {{
                game.Name, 
                game.TitleIds.ToDictionary(k => k, _ => game.Versions)
            }},
            Author = $"{server.Owner} (Generated by Patchwork)",
            Notes = $"{server.Description}\n(Autogenerated by Patchwork)",
            PatchVersion = 1.0,
            Patch = patchEntries.ToArray()
        });
    }
}
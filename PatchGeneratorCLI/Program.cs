using PatchGenerator;
using System.CommandLine;
using PatchGenerator.Tests;

namespace PatchGeneratorCLI;

internal static class Program
{
    // command line args
    
    private static readonly Option<string> prxPathOption = new Option<string>("--prx", "-p")
    {
        Description = "Patchwork PRX file",
        Required = true
    }.AcceptLegalFilePathsOnly();
        
    private static readonly Option<string> configFolderPathOption = new Option<string>("--config-dir", "-c")
    {
        Description = "Config directory",
        Required = true
    }.AcceptLegalFilePathsOnly();
        
    private static readonly Option<string> patchFileOutputPathOption = new Option<string>("--patch-output", "-o")
    {
        Description = "Output patch YAML file",
        Required = true
    }.AcceptLegalFilePathsOnly();

    private static readonly Option<string> patchConfigInputPathOption = new Option<string>("--patch-config-input", "-i")
    {
        Description = "Input patch config YAML file",
        Required = false
    }.AcceptLegalFilePathsOnly();
        
    private static readonly Option<string> patchConfigOutputPathOption = new Option<string>("--patch-config-output", "-u")
    {
        Description = "Output patch config YAML file",
        Required = false
    }.AcceptLegalFilePathsOnly();
    
    
    // main stuff
    
    private static void Main(string[] args)
    {
        var rootCommand = new RootCommand("RPCS3 patch generator for Patchwork");
        rootCommand.Options.Add(prxPathOption);
        rootCommand.Options.Add(configFolderPathOption);
        rootCommand.Options.Add(patchFileOutputPathOption);
        rootCommand.Options.Add(patchConfigInputPathOption);
        rootCommand.Options.Add(patchConfigOutputPathOption);
        rootCommand.SetAction(RootCommandAction);
        rootCommand.Parse(args).Invoke();
    }
    
    private static void RootCommandAction(ParseResult parseResult)
    {
        string prxPath = parseResult.GetRequiredValue(prxPathOption);
        string configFolderPath = parseResult.GetRequiredValue(configFolderPathOption);
        string outputPath = parseResult.GetRequiredValue(patchFileOutputPathOption);
        string? patchConfigInputPath = parseResult.GetValue(patchConfigInputPathOption);
        string? patchConfigOutputPath = parseResult.GetValue(patchConfigOutputPathOption);

        GenerateAndSavePatches(
            prxPath, 
            configFolderPath, 
            outputPath,
            patchConfigInputPath,
            patchConfigOutputPath);
    }

    private static void GenerateAndSavePatches
    (
        string prxPath, 
        string configFolderPath, 
        string patchFileOutputPath,
        string? patchConfigInputPath,
        string? patchConfigOutputPath
    )
    {
        var patches = PatchFile.From(prxPath, configFolderPath);
        patches.Save(patchFileOutputPath);

        if (patchConfigOutputPath == null) return;

        PatchConfig patchConfig;
        
        if (patchConfigInputPath is null)
        {
            patchConfig = new PatchConfig();
        }
        else
        {
            var patchConfigInputYaml = File.ReadAllText(patchConfigInputPath);
            patchConfig = PatchConfig.From(patchConfigInputYaml);
        }
        
        patchConfig.AddAllPatchesFromPatchFile(
            patches, new PatchSettings { Enabled = true }
        );
        
        patchConfig.Save(patchConfigOutputPath);
    }
}
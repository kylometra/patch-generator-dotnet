using PatchGenerator;
using System.CommandLine;
using PatchGenerator.Tests;

namespace PatchGeneratorCLI;

internal static class Program
{
    // command line args
    
    private static readonly Option<string> prxPathOption = new Option<string>("--input", "-i")
    {
        Description = "Patchwork PRX file",
        Required = true
    }.AcceptLegalFilePathsOnly();
        
    private static readonly Option<string> configFolderPathOption = new Option<string>("--config", "-c")
    {
        Description = "Config directory",
        Required = true
    }.AcceptLegalFilePathsOnly();
        
    private static readonly Option<string> outputPathOption = new Option<string>("--output", "-o")
    {
        Description = "Output YAML file",
        Required = true
    }.AcceptLegalFilePathsOnly();
    
    
    // main stuff
    
    private static void Main(string[] args)
    {
        var rootCommand = new RootCommand("RPCS3 patch generator for Patchwork");
        rootCommand.Options.Add(prxPathOption);
        rootCommand.Options.Add(configFolderPathOption);
        rootCommand.Options.Add(outputPathOption);
        rootCommand.SetAction(RootCommandAction);
        rootCommand.Parse(args).Invoke();
    }
    
    private static void RootCommandAction(ParseResult parseResult)
    {
        string prxPath = parseResult.GetRequiredValue(prxPathOption);
        string configFolderPath = parseResult.GetRequiredValue(configFolderPathOption);
        string outputPath = parseResult.GetRequiredValue(outputPathOption);

        GenerateAndSavePatches(prxPath, configFolderPath, outputPath);
    }

    private static void GenerateAndSavePatches(string prxPath, string configFolderPath, string outputPath)
    {
        var patches = PatchFile.From(prxPath, configFolderPath);
        patches.Save(outputPath);
    }
}
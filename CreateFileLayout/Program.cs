namespace RojaVida.Utility.Console;

internal static class Program
{
  private static async Task<int> Main(string[] args)
  {
    var rootCommand = new RootCommand("Creates a Rider C# file layout from a template file and your custom layout xml files. See the README.md for more information.");
    var layoutFileOption = new Option<string>("--layoutJSON")
    {
      Description = "The layout JSON file. This is the file that contains the configuration for the file layout. See the README.md for more information.",
    };
    rootCommand.Options.Add(layoutFileOption);
    var outputOption = new Option<string>("--output")
    {
      Description = """The location and and name of the output file. Recommended name is "file_layout.xml".""",
    };
    rootCommand.Options.Add(outputOption);

    rootCommand.SetAction(async arguments =>
      await CreateLayoutFile(arguments.GetRequiredValue(layoutFileOption), arguments.GetRequiredValue(outputOption))
        .ConfigureAwait(false));

    var argumentResult = rootCommand.Parse(args);

    return await argumentResult.InvokeAsync().ConfigureAwait(false);
  }

  private static async Task CreateLayoutFile(string layoutFile, string output)
  {
    var newFileLayoutBody = new StringBuilder();
    var templateConfiguration = JsonConvert.DeserializeObject<Layout>(await File.ReadAllTextAsync(layoutFile));

    if (templateConfiguration?.FileLayout.Any() != true) return;

    var templateFile = await File.ReadAllTextAsync(templateConfiguration.Template);
    foreach (var layout in templateConfiguration.FileLayout)
    {
      var pathAndFilename = $"{templateConfiguration.LayoutFileLocation}{layout.FileName}".Trim();
      if (string.IsNullOrWhiteSpace(pathAndFilename)) continue;

      var fileLines = await File.ReadAllLinesAsync(pathAndFilename).ConfigureAwait(false);
      var tempFile = new StringBuilder();

      if (fileLines.Length < 1) continue;

      foreach (var line in fileLines.Where(item => !layout.IgnoreTheseStrings.Contains(item.TrimStart(), StringComparer.Ordinal)))
        tempFile.AppendLine(line);
      newFileLayoutBody.AppendLine(tempFile.ToString());
    }

    var newFileLayout = templateFile.Replace(templateConfiguration.TemplateReplaceValue, newFileLayoutBody.ToString().Trim());
    if (File.Exists(output)) File.Delete(output);

    await File.WriteAllTextAsync(output, newFileLayout, Encoding.UTF8);

    System.Console.WriteLine(newFileLayout);
  }
}
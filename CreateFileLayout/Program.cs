// See https://aka.ms/new-console-template for more information

using System.Text;

const string _LAYOUT_JSON = "/home/chrisb/Development/cbuttars-git/Rider-C_Sharp_Layout/CreateFileLayout/templates/layout.json";

var newFileLayoutBody = new StringBuilder();

var templateConfiguration = JsonConvert.DeserializeObject<Layout>(await File.ReadAllTextAsync(_LAYOUT_JSON));

if(templateConfiguration?.FileLayout.Any() != true) return;


  var templateFile = await File.ReadAllTextAsync(templateConfiguration.Template);
  foreach (var layout in templateConfiguration.FileLayout)
  {
    var pathAndFilename = $"{templateConfiguration.LayoutFileLocation}{layout.FileName}".Trim();
    if (string.IsNullOrWhiteSpace(pathAndFilename)) continue;
    
      var fileLines = await File.ReadAllLinesAsync(pathAndFilename).ConfigureAwait(false);
      var tempFile = new StringBuilder();

      if(fileLines.Length < 1) continue;
      
      foreach (var line in fileLines.Where(item => !layout.IgnoreTheseStrings.Contains(item.TrimStart(), StringComparer.Ordinal)))
          tempFile.AppendLine(line);
      newFileLayoutBody.AppendLine(tempFile.ToString());
    
  }
  var newFileLayout = templateFile.Replace(templateConfiguration.TemplateReplaceValue, newFileLayoutBody.ToString().Trim());
  if(File.Exists(templateConfiguration.Output)) File.Delete(templateConfiguration.Output);

  await File.WriteAllTextAsync(templateConfiguration.Output, newFileLayout, Encoding.UTF8);

Console.WriteLine(newFileLayout);
  
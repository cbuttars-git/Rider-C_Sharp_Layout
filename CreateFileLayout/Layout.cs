namespace RojaVida.Utility.Console;

public record Layout(
  
    [JsonProperty("template")] 
    string Template,
    
    [JsonProperty("template_replace_value")] 
    string TemplateReplaceValue,
    
    [JsonProperty("layout_file_location")]
    string LayoutFileLocation,
    
    [JsonProperty("file_layout")] 
    IReadOnlyList<FileLayout> FileLayout
  );
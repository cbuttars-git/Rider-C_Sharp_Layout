namespace RojaVida.Utility.Console;

public record FileLayout(
  
  [JsonProperty("ignore_these_strings")]
  IReadOnlyList<string> IgnoreTheseStrings,
  
  [JsonProperty("file_name")]
  string FileName
);
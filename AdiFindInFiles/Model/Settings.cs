using System.ComponentModel;
using Newtonsoft.Json;

namespace AdiFindInFiles.Model;

public class Settings
{
    public uint MaxPreviewSize { get; set; }
    public bool SubDirs { get; set; }
    public bool WholeWord { get; set; }
    public bool MatchCase { get; set; }
    public int SearchMinMB { get; set; }
    public int SearchMaxMB { get; set; }
    public string SearchText { get; set; }
    public string Extension { get; set; }
    public string Path { get; set; }
    public string ExcludeFolders { get; set; }

    [DefaultValue(10)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public int MaxHistoryItems { get; set; }

    [DefaultValue(400)]            
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public double MaxPreviewWidth { get; set; }
         
    [DefaultValue(600)]            
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public int WindowHeight { get; set; }
         
    [DefaultValue(600)]            
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public int WindowWidth { get; set; }
         
    [DefaultValue(140)]            
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public int LocColWidth { get; set; }
         
    [DefaultValue(400)]            
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public int ResColWitdth { get; set; }
    
    [DefaultValue("Light")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
    public string Theme { get; set; }
}
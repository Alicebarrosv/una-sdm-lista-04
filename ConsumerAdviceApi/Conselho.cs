using System.Dynamic;
using System.Text.Json.Serialization;

public class Slip
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("advice")]
    public string Advice { get; set; }
}

public class Conselho
{
    [JsonPropertyName("slip")]
    public Slip Slip { get; set; }
}

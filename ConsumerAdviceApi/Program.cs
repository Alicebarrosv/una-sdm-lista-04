using System.Text.Json;
using static System.Console;

string url = "https://api.adviceslip.com/advice";

try
{
    using var client = new HttpClient();
    var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode();
    
    var content = await response.Content.ReadAsStringAsync();
    var conselho = JsonSerializer.Deserialize<Conselho>(content);

    WriteLine($"Conselho de hoje: {conselho.Slip.Advice}");

}
catch(Exception ex)
{
    WriteLine($"Error: {ex.Message}");
}

    
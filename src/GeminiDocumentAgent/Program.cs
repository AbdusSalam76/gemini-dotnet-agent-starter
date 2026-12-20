using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace GeminiDocumentAgent
{
internal class Program
{
private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
static async Task Main()
{
    string apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
    if (string.IsNullOrWhiteSpace(apiKey))
    {
        Console.WriteLine("Set GEMINI_API_KEY environment variable before running.");
        return;
    }

    string sampleInvoiceText = "Invoice #INV-2026-884 from Northwind Logistics Ltd. Total due: \$4,250.00 USD by 2026-12-30.";
    string structuredJson = await ExtractInvoiceJsonAsync(apiKey, sampleInvoiceText);

    Console.WriteLine("Validated JSON Output:");
    Console.WriteLine(structuredJson);
}

private static async Task<string> ExtractInvoiceJsonAsync(string apiKey, string rawText)
{
    string endpoint = \$"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

    var payload = new
    {
        contents = new[]
        {
            new
            {
                parts = new[]
                {
                    new { text = \$"Extract invoiceNumber, vendorName, amount, currency, and dueDate from: {rawText}" }
                }
            }
        },
        generationConfig = new
        {
            responseMimeType = "application/json"
        }
    };

    string jsonBody = JsonSerializer.Serialize(payload);
    using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
    using HttpResponseMessage response = await Http.PostAsync(endpoint, content);
    response.EnsureSuccessStatusCode();

    return await response.Content.ReadAsStringAsync();
}
}
}
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

class Program
{
    private static readonly string apiKey = "your-api-key";

    static async Task Main()
    {
        Console.Write("Hikaye Türünü Seçiniz (Macera, Korku, Bilim Kurgu, Fantastik, Komedi): ");
        string genre = Console.ReadLine();

        Console.Write("Ana karakteriniz kim: ");
        string character = Console.ReadLine();

        Console.Write("Hikaye nerede geçiyor: ");
        string setting = Console.ReadLine();

        Console.Write("Hikayenin uzunluğu (kısa/orta/uzun): ");
        string length = Console.ReadLine();

        string prompt = $"{genre} türünde bir hikaye yaz. Baş karakterin adı {character}. Hikaye {setting} bölgesinde geçiyor. {length} bir hikaye olsun. Giriş, gelişme ve sonuç içermeli.";

        string story = await GenerateStory(prompt);
        Console.WriteLine();
        Console.WriteLine("--- AI Tarafında Oluşturulan Hikaye ---\n");
        Console.WriteLine(story);

        string imagePrompt = $@"A cinematic illustration for a {genre} story. Main character: {character}. Location: {setting}. Atmospheric, detailed, digital art.";
        await GenerateImage(imagePrompt);
    }

    static async Task<string> GenerateStory(string prompt)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var requestBody = new
        {
            model = "gpt-4-turbo",
            messages = new[]
            {
                new {role="system", content="You are a creative story writer."},
                new {role="user",content=prompt}
            },
            max_tokens = 1000
        };
        string jsonBody = JsonConvert.SerializeObject(requestBody);
        var jsonContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");
        HttpResponseMessage response = await client.PostAsync("https://api.openai.com/v1/chat/completions", jsonContent);

        string responseContent = await response.Content.ReadAsStringAsync();
        JsonDocument doc = JsonDocument.Parse(responseContent);
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }

    static async Task GenerateImage(string imagePrompt)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var requestBody = new
        {
            prompt = imagePrompt,
            n = 1,
            size = "1024x1024"
        };

        string jsonBody = JsonConvert.SerializeObject(requestBody);
        var jsonContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync("https://api.openai.com/v1/images/generations", jsonContent);

        string responseContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine(responseContent);

    }
}
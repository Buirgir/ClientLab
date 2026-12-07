using System.Text.Json;

using ClientLab;

HttpClient client = new();
client.BaseAddress = new Uri("https://api.chucknorris.io/");
HttpResponseMessage result = client.GetAsync("jokes/random").Result;

string json = result.Content.ReadAsStringAsync().Result;

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};




chuckNorrisJoke Joke = JsonSerializer.Deserialize<chuckNorrisJoke>(json, options);
Console.WriteLine(Joke.Value);
Console.ReadLine();
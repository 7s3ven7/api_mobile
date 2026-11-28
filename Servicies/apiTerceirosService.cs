using System.Text.Json;

namespace Services
{
    public class apiTerceirosService
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly string apiKey = "UPFJ5NTBUKMK599AVDZNST7R5";
        private static readonly string baseUrl = "https://weather.visualcrossing.com/VisualCrossingWebServices/rest/services/timeline/";

        public static async Task<JsonDocument?> Get(string latitudo, string longitude)
        {
            try
            {

                string completeUrl = $"{baseUrl}{latitudo},{longitude}?unitGroup=metric&key={apiKey}";

                var response = await client.GetStringAsync(completeUrl);

                var data = JsonDocument.Parse(response);

                return data;

            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Erro na requisição: {e.Message}");
                return null;
            }
        }

    }

}

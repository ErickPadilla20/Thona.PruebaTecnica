using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Serialization;

public class CatalogoCpService
{
    private static readonly HttpClient client = new HttpClient
    {
        BaseAddress = new Uri("https://thona-api-desarrollo.azurewebsites.net/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<CatalogoCpResponse> ObtenerPorCpAsync(string cp)
    {
        try
        {
            var response = await client.GetAsync($"api/CatalogoCP?CP={cp}");

            if (!response.IsSuccessStatusCode)
                return null;

            var xml = await response.Content.ReadAsStringAsync();

            System.Diagnostics.Debug.WriteLine(xml);

            var serializer = new XmlSerializer(typeof(CatalogoCpResponse));

            using (var reader = new StringReader(xml))
            {
                var result = (CatalogoCpResponse)serializer.Deserialize(reader);

                if (result == null || result.Colonias == null)
                    return null;

                return result;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("ERROR: " + ex.Message);
            throw;
        }
    }
}
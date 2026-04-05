using System.Net;
using System.Net.Http;

namespace CFMStats.Sync.Services
{
    public class UrlDataReaderService
    {
        private static readonly HttpClient _httpClient = new();

        public static string GetDataFromUrl(string url)
        {
            return HttpClient(url);
        }

        private static string HttpClient(string url)
        {
            //var request = new HttpRequestMessage(HttpMethod.Get, url);
            //var response = httpClient.Send(request);
            //using var reader = new StreamReader(response.Content.ReadAsStream());
            //var responseBody = reader.ReadToEnd();

            var response = _httpClient.GetStringAsync(url).Result;

            return response;
        }

        //public static string WebClient(string url)
        //{
        //    var webClient = new WebClient();
        //    var returnString = webClient.DownloadString(url);

        //    return returnString;
        //}
    }
}
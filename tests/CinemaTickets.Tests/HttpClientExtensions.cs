using System.Text.RegularExpressions;

namespace CinemaTickets.Tests
{
    public static class HttpClientExtensions
    {
        // Opens the page, takes the hidden antiforgery token from it and sends the form.
        public static async Task<HttpResponseMessage> PostFormAsync(this HttpClient client, string url, Dictionary<string, string> fields)
        {
            var html = await client.GetStringAsync(url);
            var token = Regex.Match(html, "__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            fields["__RequestVerificationToken"] = token;

            return await client.PostAsync(url, new FormUrlEncodedContent(fields));
        }
    }
}

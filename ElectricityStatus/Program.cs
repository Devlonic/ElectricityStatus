using AngleSharp;
using AngleSharp.Dom;
using System.Text.RegularExpressions;

namespace ElectricityStatus
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://energy.volyn.ua/");
            var msg = new HttpRequestMessage(HttpMethod.Post, "spozhyvacham/perervy-u-elektropostachanni/chomu-nemaie-elektropostachannia/");
            msg.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "formCity", "" },
                { "formStreet", "" }
            });
            var resp = await client.SendAsync(msg);
            resp.EnsureSuccessStatusCode();
            var content = await resp.Content.ReadAsStringAsync();

            IConfiguration config = Configuration.Default;

            //Create a new context for evaluating webpages with the given config
            IBrowsingContext context = BrowsingContext.New(config);

            //Create a virtual request to specify the document to load (here from our fixed string)
            IDocument document = await context.OpenAsync(req => req.Content(content));
            var table = document.QuerySelector("table");
            if ( table == null )
                return;
            var rows = table.Children.ToArray()[0].Children.ToArray();
            var positionOfData = rows[0].Children.ToList().FindIndex(0, c => c.TextContent.ToLower().Contains("дата та час відключення"));
            var data = rows[1].Children[positionOfData];
            Console.WriteLine($"Дата та час відключення: {data.TextContent.Trim()}");
            var dateOfShutdown = data.TextContent.Substring(0, 16);
            var dateOfRestore = data.TextContent.Substring(16, 16);
        }
    }
}

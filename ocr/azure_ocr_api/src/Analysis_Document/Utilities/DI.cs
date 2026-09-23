using Azure;
using Azure.AI.DocumentIntelligence;

namespace Analysis_Document.Utilities
{
    public class DI
    {
        public static IServiceProvider ServiceProvider { get; set; }

       /* public DIClientMinioService(IConfiguration configuration)
        {
            AzureKeyCredential credential = new AzureKeyCredential(configuration["Azure:Key"]);
            DocumentIntelligenceClient client = new DocumentIntelligenceClient(new Uri(configuration["Azure:Endpoint"]), credential);

        }*/

        
    }
}
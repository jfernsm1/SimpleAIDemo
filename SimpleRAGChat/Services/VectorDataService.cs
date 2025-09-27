using Azure;
using Azure.Search.Documents.Indexes;
using Microsoft.SemanticKernel.Connectors.AzureAISearch;
using SimpleRAGChat.Options;

namespace SimpleRAGChat.Services
{
    public class VectorDataService
    {
        private readonly ApplicationConfig _appConfig;

        public VectorDataService(ApplicationConfig appConfig)
        {
            _appConfig = appConfig;
        }

        public string GetData()
        {
            var vectorStore = new AzureAISearchVectorStore(new SearchIndexClient(
                    new Uri(_appConfig.AzureAISearchConfig.Endpoint),
                    new AzureKeyCredential(_appConfig.AzureAISearchConfig.ApiKey)));
            // var collection = vectorStore.GetCollection<string, Glossary>("skglossary");

            return "VectorDataService is working";
        }
    }
}


using Azure.AI.OpenAI;
using Azure;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using OpenAI;
using SimpleRAGChat.Options;
using System.Data;
using SimpleRAGChat.Models;
using SimpleRAGChat.Services;
using SimpleRAGChat.Common;

namespace SimpleRAGChat
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Configure configuration and load the application configuration.
            builder.Configuration.AddUserSecrets<Program>();
            builder.Services.Configure<RagConfig>(builder.Configuration.GetSection(RagConfig.ConfigSectionName));
            var appConfig = new ApplicationConfig(builder.Configuration);


            CancellationTokenSource appShutdownCancellationTokenSource = new();
            CancellationToken appShutdownCancellationToken = appShutdownCancellationTokenSource.Token;
            builder.Services.AddKeyedSingleton("AppShutdown", appShutdownCancellationTokenSource);

            // Register the kernel with the dependency injection container
            // and add Chat Completion and Text Embedding Generation services.
            var kernelBuilder = builder.Services.AddKernel();

            switch (appConfig.RagConfig.AIChatService)
            {
                case "AzureOpenAI":
                    kernelBuilder.AddAzureOpenAIChatCompletion(
                        appConfig.AzureOpenAIConfig.ChatDeploymentName,
                        appConfig.AzureOpenAIConfig.Endpoint,
                        //new AzureCliCredential()
                        appConfig.AzureOpenAIConfig.ApiKey);
                    break;
                case "OpenAI":
                    kernelBuilder.AddOpenAIChatCompletion(
                        appConfig.OpenAIConfig.ModelId,
                        appConfig.OpenAIConfig.ApiKey,
                        appConfig.OpenAIConfig.OrgId);
                    break;
                default:
                    throw new NotSupportedException($"AI Chat Service type '{appConfig.RagConfig.AIChatService}' is not supported.");
            }

            switch (appConfig.RagConfig.AIEmbeddingService)
            {
                case "AzureOpenAIEmbeddings":
                    builder.Services.AddSingleton<IEmbeddingGenerator>(
                        sp => new AzureOpenAIClient(new Uri(appConfig.AzureOpenAIEmbeddingsConfig.Endpoint),
                                        // new AzureCliCredential()
                                        new AzureKeyCredential(appConfig.AzureOpenAIEmbeddingsConfig.ApiKey))
                            .GetEmbeddingClient(appConfig.AzureOpenAIEmbeddingsConfig.DeploymentName)
                            .AsIEmbeddingGenerator());
                    break;
                case "OpenAIEmbeddings":
                    builder.Services.AddSingleton<IEmbeddingGenerator>(
                        sp => new OpenAIClient(appConfig.OpenAIEmbeddingsConfig.ApiKey)
                            .GetEmbeddingClient(appConfig.OpenAIEmbeddingsConfig.ModelId)
                            .AsIEmbeddingGenerator());
                    break;
                default:
                    throw new NotSupportedException($"AI Embedding Service type '{appConfig.RagConfig.AIEmbeddingService}' is not supported.");
            }


            // Add the configured vector store record collection type to the
            // dependency injection container.
            switch (appConfig.RagConfig.VectorStoreType)
            {
                case "AzureAISearch":
                    // Add the necessary using directive for Azure.AI.OpenAI.Extensions if it is missing.

                    // Ensure the required NuGet package is installed:
                    // Install-Package Azure.AI.OpenAI.Extensions

                    // Update the code to use the correct extension method for adding Azure AI Search collection.
                    kernelBuilder.Services.AddAzureAISearchCollection<TextSnippet<string>>(
                        appConfig.RagConfig.CollectionName,
                        new Uri(appConfig.AzureAISearchConfig.Endpoint),
                        new AzureKeyCredential(appConfig.AzureAISearchConfig.ApiKey));
                    break;
                case "Qdrant":
                    kernelBuilder.Services.AddQdrantCollection<Guid, TextSnippet<Guid>>(
                        appConfig.RagConfig.CollectionName,
                        appConfig.QdrantConfig.Host,
                        appConfig.QdrantConfig.Port,
                        appConfig.QdrantConfig.Https,
                        appConfig.QdrantConfig.ApiKey);
                    break;
                default:
                    throw new NotSupportedException($"Vector store type '{appConfig.RagConfig.VectorStoreType}' is not supported.");
            }


            // Register all the other required services.
            switch (appConfig.RagConfig.VectorStoreType)
            {
                case "AzureAISearch":
                case "CosmosMongoDB":
                case "CosmosNoSql":
                case "InMemory":
                case "Redis":
                    RegisterServices<string>(builder, kernelBuilder, appConfig);
                    break;
                case "Qdrant":
                case "Weaviate":
                    RegisterServices<Guid>(builder, kernelBuilder, appConfig);
                    break;
                default:
                    throw new NotSupportedException($"Vector store type '{appConfig.RagConfig.VectorStoreType}' is not supported.");
            }



            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            builder.Services.AddOpenApiDocument();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.UseSwagger();
                //app.UseSwaggerUI();

                // Add OpenAPI 3.0 document serving middleware
                // Available at: http://localhost:<port>/swagger/v1/swagger.json
                app.UseOpenApi();

                // Add web UIs to interact with the document
                // Available at: http://localhost:<port>/swagger
                app.UseSwaggerUi(); // UseSwaggerUI Protected by if (env.IsDevelopment())
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

        static void RegisterServices<TKey>(WebApplicationBuilder builder, IKernelBuilder kernelBuilder, ApplicationConfig vectorStoreRagConfig)
    where TKey : notnull
        {
            // Add a text search implementation that uses the registered vector store record collection for search.
            kernelBuilder.AddVectorStoreTextSearch<TextSnippet<TKey>>();

            // Add the key generator and data loader to the dependency injection container.
            builder.Services.AddSingleton<UniqueKeyGenerator<Guid>>(new UniqueKeyGenerator<Guid>(() => Guid.NewGuid()));
            builder.Services.AddSingleton<UniqueKeyGenerator<string>>(new UniqueKeyGenerator<string>(() => Guid.NewGuid().ToString()));
            builder.Services.AddSingleton<IDataLoader, DataLoader<TKey>>();

            builder.Services.AddSingleton<RAGChatService<TKey>>();
            // Add the main service for this application.
            builder.Services.AddHostedService<RAGChatService<TKey>>(provider => provider.GetService<RAGChatService<TKey>>());
        }

    }
}

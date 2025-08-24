// Copyright (c) Microsoft. All rights reserved.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using VectorStoreRAGJF.Options;

namespace VectorStoreRAGJF.samples;
internal class Step1_CreateKernel
{
    public async Task CreateKernelAsync(ApplicationConfig appConfig)
    {
        // Create a kernel with OpenAI chat completion using ChatClient
        Kernel kernel = Kernel.CreateBuilder()
            .AddAzureOpenAIChatClient(
                deploymentName: appConfig.AzureOpenAIConfig.ChatDeploymentName,
                apiKey: appConfig.AzureOpenAIConfig.ApiKey,
                endpoint: appConfig.AzureOpenAIConfig.Endpoint)
            //.AddOpenAIChatClient(
            //    modelId: TestConfiguration.OpenAI.ChatModelId,
            //    apiKey: TestConfiguration.OpenAI.ApiKey)
            .Build();

        // Example 1. Invoke the kernel with a prompt and display the result
        Console.WriteLine(await kernel.InvokePromptAsync("What color is the sky?").ConfigureAwait(true));
        Console.WriteLine();

        // Example 2. Invoke the kernel with a templated prompt and display the result
        KernelArguments arguments = new() { { "topic", "sea" } };
        Console.WriteLine(await kernel.InvokePromptAsync("What color is the {{$topic}}?", arguments).ConfigureAwait(true));
        Console.WriteLine();

        // Example 3. Invoke the kernel with a templated prompt and stream the results to the display
        await foreach (var update in kernel.InvokePromptStreamingAsync("What color is the {{$topic}}? Provide a detailed explanation.", arguments).ConfigureAwait(true))
        {
            Console.Write(update);
        }

        Console.WriteLine(string.Empty);

        // Example 4. Invoke the kernel with a templated prompt and execution settings
        arguments = new(new OpenAIPromptExecutionSettings { MaxTokens = 500, Temperature = 0.5 }) { { "topic", "dogs" } };
        Console.WriteLine(await kernel.InvokePromptAsync("Tell me a story about {{$topic}}", arguments).ConfigureAwait(true));

        // Example 5. Invoke the kernel with a templated prompt and execution settings configured to return JSON
#pragma warning disable SKEXP0010
        arguments = new(new OpenAIPromptExecutionSettings { ResponseFormat = "json_object" }) { { "topic", "chocolate" } };
        Console.WriteLine(await kernel.InvokePromptAsync("Create a recipe for a {{$topic}} cake in JSON format", arguments).ConfigureAwait(true));
    }
}

// Copyright The OpenTelemetry Authors
// SPDX-License-Identifier: Apache-2.0

using System.ClientModel;
using System.ClientModel.Primitives;
using System.Net.Http;
using OpenAI;
using OpenAI.Chat;
using TestApplication.OpenAI;
using TestApplication.Shared;

ConsoleHelper.WriteSplashScreen(args);

using var handler = new CannedChatCompletionHandler();
using var httpClient = new HttpClient(handler);

var options = new OpenAIClientOptions
{
    Endpoint = new Uri("http://localhost/v1"),
    Transport = new HttpClientPipelineTransport(httpClient)
};

var client = new ChatClient("gpt-4o-mini", new ApiKeyCredential("test-key"), options);

ChatCompletion completion = await client.CompleteChatAsync([new UserChatMessage("Say hello")]).ConfigureAwait(false);

Console.WriteLine(completion.Content[0].Text);

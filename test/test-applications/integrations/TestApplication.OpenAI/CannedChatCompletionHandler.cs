// Copyright The OpenTelemetry Authors
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Net.Http;
using System.Text;

namespace TestApplication.OpenAI;

/// <summary>
/// Answers every request with a fixed chat completion, so the test needs no OpenAI endpoint.
/// </summary>
internal sealed class CannedChatCompletionHandler : HttpMessageHandler
{
    private const string ChatCompletionJson =
        """
        {
          "id": "chatcmpl-test",
          "object": "chat.completion",
          "created": 1700000000,
          "model": "gpt-4o-mini",
          "choices": [
            {
              "index": 0,
              "message": { "role": "assistant", "content": "Hello!" },
              "finish_reason": "stop"
            }
          ],
          "usage": { "prompt_tokens": 5, "completion_tokens": 2, "total_tokens": 7 }
        }
        """;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            RequestMessage = request,
            Content = new StringContent(ChatCompletionJson, Encoding.UTF8, "application/json")
        };

        return Task.FromResult(response);
    }
}

// Copyright The OpenTelemetry Authors
// SPDX-License-Identifier: Apache-2.0

using IntegrationTests.Helpers;
using OpenTelemetry.Proto.Trace.V1;

namespace IntegrationTests;

public class OpenAITests : TestHelper
{
    public OpenAITests(ITestOutputHelper output)
        : base("OpenAI", output)
    {
    }

    [Theory]
    [Trait("Category", "EndToEnd")]
    [MemberData(nameof(LibraryVersion.OpenAI), MemberType = typeof(LibraryVersion))]
    public void SubmitsTraces(string packageVersion)
    {
        using var collector = new MockSpansCollector(Output);
        SetExporter(collector);

        // The test application does not set the OpenAI telemetry switch,
        // so this span exists only if auto-instrumentation turned it on.
        collector.Expect("OpenAI.ChatClient", IsChatSpan);

        RunTestApplication(new TestSettings
        {
            PackageVersion = packageVersion
        });

        collector.AssertExpectations();
    }

    [Theory]
    [Trait("Category", "EndToEnd")]
    [MemberData(nameof(LibraryVersion.OpenAI), MemberType = typeof(LibraryVersion))]
    public void SubmitsMetrics(string packageVersion)
    {
        using var collector = new MockMetricsCollector(Output);
        SetExporter(collector);

        SetEnvironmentVariable("OTEL_DOTNET_AUTO_METRICS_INSTRUMENTATION_ENABLED", "false");
        SetEnvironmentVariable("OTEL_DOTNET_AUTO_METRICS_OPENAI_INSTRUMENTATION_ENABLED", "true");

        collector.Expect("OpenAI.ChatClient", metric => metric.Name == "gen_ai.client.operation.duration");

        RunTestApplication(new TestSettings
        {
            PackageVersion = packageVersion
        });

        collector.AssertExpectations();
    }

    private static bool IsChatSpan(Span span)
    {
        return span.Kind == Span.Types.SpanKind.Client &&
               span.Attributes.Any(x => x.Key == "gen_ai.operation.name" && x.Value.StringValue == "chat") &&
               span.Attributes.Any(x => x.Key == "gen_ai.request.model" && x.Value.StringValue == "gpt-4o-mini") &&
               span.Attributes.Any(x => x.Key == "gen_ai.usage.input_tokens" && x.Value.IntValue == 5);
    }
}

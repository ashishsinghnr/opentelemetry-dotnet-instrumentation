// Copyright The OpenTelemetry Authors
// SPDX-License-Identifier: Apache-2.0

namespace OpenTelemetry.AutoInstrumentation.Configurations;

/// <summary>
/// Turns on the telemetry built into the OpenAI .NET SDK, which is off by default.
/// </summary>
internal static class OpenAITelemetrySwitch
{
    private const string SwitchName = "OpenAI.Experimental.EnableOpenTelemetry";
    private const string EnvironmentVariableName = "OPENAI_EXPERIMENTAL_ENABLE_OPEN_TELEMETRY";

    public static void Enable()
    {
        // The SDK reads this switch before the environment variable, so setting it
        // would override a value the application chose through either of them.
        if (!AppContext.TryGetSwitch(SwitchName, out _) &&
            string.IsNullOrEmpty(Environment.GetEnvironmentVariable(EnvironmentVariableName)))
        {
            AppContext.SetSwitch(SwitchName, true);
        }
    }
}

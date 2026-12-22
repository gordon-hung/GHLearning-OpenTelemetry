using GHLearning.OpenTelemetrySample.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GHLearning.OpenTelemetrySampleTests;

/// <summary>
/// Hosts the real startup pipeline in memory with the OpenTelemetry SDK turned off, so nothing is exported.
/// </summary>
public sealed class IsolatedAppFactory(string environment = "Development") : WebApplicationFactory<WeatherForecastController>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("ServiceName", "isolated-tests")
			.UseSetting("OTEL_SDK_DISABLED", "true")
			.UseSetting("OtelExporterOtlpEndpoint", "http://otlp.invalid:4317/");
}

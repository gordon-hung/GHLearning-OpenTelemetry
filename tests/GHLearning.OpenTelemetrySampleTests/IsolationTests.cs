using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace GHLearning.OpenTelemetrySampleTests;

public sealed class IsolationTests
{
	[Fact]
	public void Telemetry_Is_Not_Exported()
	{
		using var factory = new IsolatedAppFactory();

		Assert.All(
			[
				factory.Services.GetRequiredService<TracerProvider>(),
				factory.Services.GetRequiredService<MeterProvider>(),
				factory.Services.GetRequiredService<LoggerProvider>()
			],
			(BaseProvider x) => Assert.StartsWith("Noop", x.GetType().Name));
	}
}

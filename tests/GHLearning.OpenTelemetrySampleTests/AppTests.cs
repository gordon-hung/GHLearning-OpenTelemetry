using System.Net;
using System.Net.Http.Json;
using CorrelationId;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using OpenTelemetry.Instrumentation.AspNetCore;

namespace GHLearning.OpenTelemetrySampleTests;

public sealed class AppTests
{
	[Fact]
	public async Task WeatherForecast_Returns_Five_Days()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var forecasts = await client.GetFromJsonAsync<OpenTelemetrySample.WeatherForecast[]>("/api/weatherforecast");

		Assert.Equal(5, forecasts!.Length);
		Assert.All(forecasts, x =>
		{
			Assert.InRange(x.TemperatureC, -20, 54);
			Assert.Equal(32 + (int)(x.TemperatureC / 0.5556), x.TemperatureF);
			Assert.NotNull(x.Summary);
		});
	}

	[Fact]
	public async Task Response_Carries_Given_Correlation_Id_And_Trace_Parent()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();
		client.DefaultRequestHeaders.Add(CorrelationIdOptions.DefaultHeader, "my-correlation-id");

		using var response = await client.GetAsync("/api/weatherforecast");

		Assert.Equal("my-correlation-id", Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)));
		Assert.Matches("^00-[0-9a-f]{32}-[0-9a-f]{16}-[0-9a-f]{2}$", Assert.Single(response.Headers.GetValues(HeaderNames.TraceParent)));
	}

	[Fact]
	public async Task Response_Carries_New_Correlation_Id_When_Missing()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/api/weatherforecast");

		Assert.True(Guid.TryParse(Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)), out _));
	}

	[Theory]
	[InlineData("/api/weatherforecast", true)]
	[InlineData("/swagger/index.html", false)]
	[InlineData("/live", false)]
	[InlineData("/healthz", false)]
	[InlineData("/metrics", false)]
	[InlineData("/favicon.ico", false)]
	[InlineData("/api/events/raw", false)]
	[InlineData("/app.js", false)]
	[InlineData("/_vs/browserLink", false)]
	[InlineData("/openapi/v1.json", false)]
	[InlineData("/scalar/v1", false)]
	public void Only_Business_Requests_Are_Traced(string path, bool expected)
	{
		using var factory = new IsolatedAppFactory();
		var options = factory.Services.GetRequiredService<IOptionsMonitor<AspNetCoreTraceInstrumentationOptions>>().CurrentValue;
		var context = new DefaultHttpContext();
		context.Request.Path = path;

		Assert.Equal(expected, options.Filter!(context));
	}

	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.OK)]
	[InlineData("Development", "/metrics", HttpStatusCode.OK)]
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("dev", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}

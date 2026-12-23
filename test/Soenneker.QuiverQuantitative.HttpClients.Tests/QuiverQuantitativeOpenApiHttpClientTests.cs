using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Soenneker.QuiverQuantitative.HttpClients.Tests;

public sealed class QuiverQuantitativeOpenApiHttpClientTests
{
    [Test]
    public async Task RestrictsBearerToConfiguredOrigin()
    {
        var origin = new Uri("https://api.quiverquant.com");
        var capture = new CaptureHandler();
        using var client = new HttpClient(new QuiverQuantitativeAuthenticationHandler(origin, "test-key") { InnerHandler = capture }) { BaseAddress = origin };
        using HttpResponseMessage response = await client.GetAsync("/test");
        await Assert.That(capture.Authorization).IsEqualTo("Bearer test-key");
        await Assert.That(() => client.GetAsync("https://example.org/test")).Throws<InvalidOperationException>();
    }
}

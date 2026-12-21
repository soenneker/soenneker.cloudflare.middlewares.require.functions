using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Cloudflare.Middlewares.Require.Functions.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class RequireCloudflareMiddlewareTests : HostedUnitTest
{
    public RequireCloudflareMiddlewareTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task LocalEnvironmentSkipsRequestLookup()
    {
        using var config = new ConfigurationManager();
        config["Environment"] = "Local";
        var subject = new RequireCloudflareMiddleware(NullLogger<RequireCloudflareMiddleware>.Instance, null!, config);
        int calls = 0;
        await subject.Invoke(null!, _ =>
        {
            calls++;
            return Task.CompletedTask;
        });
        await Assert.That(calls).IsEqualTo(1);
    }
}

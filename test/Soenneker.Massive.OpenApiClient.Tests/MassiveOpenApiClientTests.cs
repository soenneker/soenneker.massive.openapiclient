using Soenneker.Tests.HostedUnit;

namespace Soenneker.Massive.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class MassiveOpenApiClientTests : HostedUnitTest
{
    public MassiveOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}

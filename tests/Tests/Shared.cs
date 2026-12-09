using System.Net;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;

namespace Tests;

public static class Shared
{
    public static IContainer CreateOpenHabContainer(INetwork network, string? containerName = null)
        => new ContainerBuilder("openhab/openhab:5.1.1")
            .WithNetwork(network)
            .WithNetworkAliases(containerName)
            .WithPortBinding(8080, true)
            .WithResourceMapping(DirectoryPath.Of(Path.Combine(Environment.CurrentDirectory, "testData", "openhab", "conf")), DirectoryPath.Of("/openhab/conf"))
            .WithResourceMapping(DirectoryPath.Of(Path.Combine(Environment.CurrentDirectory, "testData", "openhab", "userdata")), DirectoryPath.Of("/openhab/userdata"))
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilExternalTcpPortIsAvailable(8080)
                .UntilHttpRequestIsSucceeded(strategy => strategy
                    .ForPort(8080)
                    .ForStatusCode(HttpStatusCode.OK)))
            .Build();
}

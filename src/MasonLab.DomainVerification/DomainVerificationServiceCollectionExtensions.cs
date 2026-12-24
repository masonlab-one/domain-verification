using DnsClient;
using MasonLab.DomainVerification;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers <see cref="DomainVerifier"/>.</summary>
public static class DomainVerificationServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="DomainVerifier"/> with the options set in <paramref name="configure"/>, checked at startup.
    /// TXT records are read with DnsClient, using the machine's DNS servers with the cache off; register your own
    /// <see cref="ITxtRecordLookup"/> first to replace it. The clock is <see cref="TimeProvider.System"/> unless a
    /// <see cref="TimeProvider"/> is registered.
    /// </summary>
    public static IServiceCollection AddDomainVerification(this IServiceCollection services, Action<DomainVerificationOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        services.AddOptions<DomainVerificationOptions>().Configure(configure).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<DomainVerificationOptions>, DomainVerificationOptionsValidator>());
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<ITxtRecordLookup>(_ => new DnsClientTxtRecordLookup(
            new LookupClient(new LookupClientOptions { UseCache = false, Timeout = TimeSpan.FromSeconds(5), Retries = 2 })));
        services.TryAddSingleton<DomainVerifier>();
        return services;
    }
}

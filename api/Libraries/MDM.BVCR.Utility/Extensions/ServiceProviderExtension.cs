using Microsoft.Extensions.DependencyInjection;

namespace MDM.BVCR.Utility.Extensions;

public static class ServiceProviderExtension
{
    public static IServiceScope CreateScope(this IServiceProvider provider)
    {
        return provider.GetRequiredService<IServiceScopeFactory>().CreateScope();
    }
}
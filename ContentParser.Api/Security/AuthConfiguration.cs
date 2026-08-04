namespace ContentParser.Api.Security;

internal static class AuthConfiguration
{
    extension(IServiceCollection services)
    {
        private IServiceCollection AddAuthenticationSchemes()
        {
            services.AddAuthentication();
            return services;
        }

        private IServiceCollection AddAuthorizationPolicies()
        {
            services.AddAuthorization();
            return services;
        }

        internal IServiceCollection AddCustomAuth()
        {
            services.AddAuthenticationSchemes();
            services.AddAuthorizationPolicies();

            return services;
        }
    }
}
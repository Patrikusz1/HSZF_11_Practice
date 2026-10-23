namespace HSZF_08_Practice.WebAPI.Infrastructure
{
    public static class DependencyRegister
    {
        public static IServiceCollection RegisterCustomServices(this IServiceCollection services)
        {
            BusinessLogic.Infrastructure.DependencyRegister.RegisterCustomServices(services);

            // TODO: Register here your Web related interface pairs into IoC

            return services;
        }
    }
}

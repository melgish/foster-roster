namespace FosterRoster.Infrastructure;

/// <summary>
///     Marks a repository for automatic registration.
/// </summary>
internal interface IRepository;

public static class RepositoryExtensions
{
    extension(IServiceCollection services)
    {
        // ReSharper disable once UnusedMethodReturnValue.Global
        public IServiceCollection AddRepositoriesFromAssemblyContaining<T>()
        {
            IEnumerable<Type> types = typeof(T)
                .Assembly
                .GetTypes()
                .Where(t => !t.IsAbstract)
                .Where(t => t.GetInterfaces().Any(i => i == typeof(IRepository)));

            foreach (Type type in types)
            {
                services.AddScoped(type);
            }

            return services;
        }
    }
}

using System.Reflection;
using TinyBlueWhale.EngineQuery.Abstractions.Models;
using TinyBlueWhale.EngineQuery.Core.Enums;
using TinyBlueWhale.EngineQuery.DependencyInjection.Extensions;
using TinyBlueWhale.EngineQuery.Generated;
using TinyBlueWhale.EngineQuery.Metadata.Interfaces;
using TinyBlueWhale.EngineQuery.Metadata.Resolvers;
using TinyBlueWhale.EngineQuery.Playground.Shared;

namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal static class ProfileDispatch
    {
        // Only the catalog supplies types and methods. Invoke the console's actual private examples.
        internal static GeneratedSqlQuery Build(Lesson lesson, Inputs inputs)
        {
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
            var method = lesson.Validator.GetMethod(lesson.MethodFor(inputs), flags)!;
            IEntityMetadataResolver metadata = lesson.Id switch
            {
                "MultiProvider" => (IEntityMetadataResolver)lesson.Validator.GetMethod("CreateMetadataResolver", flags)!.Invoke(null, null)!,
                _ when lesson.Id.StartsWith("Attribute") => new AttributeEntityMetadataResolver(),
                _ => ProviderMetadataFactory.CreateJoinMetadataResolver()
            };
            object builder = inputs.Provider switch
            {
                "SqlServer" => ProviderQueryBuilderFactory.CreateSqlServer(metadata),
                "PostgreSql" => ProviderQueryBuilderFactory.CreatePostgreSql(metadata),
                "MySql" => ProviderQueryBuilderFactory.CreateMySql(metadata),
                _ => throw new NotSupportedException(inputs.Provider)
            };
            if (method.IsGenericMethodDefinition)
                method = method.MakeGenericMethod(builder.GetType().GetGenericArguments().Single());

            using var services = lesson.Id == "DependencyInjection" ? CreateServices(inputs) : null;
            if (services != null)
                builder = inputs.Provider switch
                {
                    "SqlServer" => services.GetRequiredService<ISqlServer2012QueryEngine>(),
                    "PostgreSql" => services.GetRequiredService<IPostgreSql93QueryEngine>(),
                    "MySql" => services.GetRequiredService<IMySql8031QueryEngine>(),
                    _ => throw new NotSupportedException(inputs.Provider)
                };
            object[] args = method.GetParameters().Length == 2 ? [builder, inputs.Filter] : [builder];
            return (GeneratedSqlQuery)method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, args, null)!;
        }

        private static ServiceProvider CreateServices(Inputs inputs)
        {
            var services = new ServiceCollection();
            services.AddEngineQuery(options => options.Add(Enum.Parse<QueryEngineProvider>(inputs.Provider),
                metadata => metadata.UseFluentMetadata(ProviderMetadataFactory.CreateJoinMetadataResolver)));
            return services.BuildServiceProvider();
        }
    }
}

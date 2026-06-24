using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoreFeature.GraphQL
{
    public static class CoreGraphQLExtensions
    {
        public static IRequestExecutorBuilder AddCoreGraphQL(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTypeExtension<CoreMutation>()
                .AddTypeExtension<CoreQuery>();
        }
    }
}

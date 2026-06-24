using HotChocolate.Execution.Configuration;
using LeaveFeature.GraphQL;
using TodoFeature.GraphQL;
using CoreFeature.GraphQL;

namespace HRMS.API.RegisterDependencies
{
    public static class GraphQLModuleRegistration
    {
        public static IRequestExecutorBuilder AddGraphQLModules(this IRequestExecutorBuilder builder)
        {
            return builder
                .AddTodosGraphQL()
                .AddLeaveGraphQL()
                .AddCoreGraphQL();
        }
    }
}

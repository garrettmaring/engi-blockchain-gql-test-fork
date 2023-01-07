using Engi.Substrate.Jobs;
using GraphQL.Types;

namespace Engi.Substrate.Server.Types.Engine;

public class CommandLineExecutionResultGraphType : ObjectGraphType<CommandLineExecutionResult>
{
    public CommandLineExecutionResultGraphType()
    {
        Field(x => x.Stdout)
            .Description("The standard output stream collected during execution.");

        Field(x => x.Stderr)
            .Description("The standard error stream collected during execution.");

        Field(x => x.ReturnCode)
            .Description("The return code that was the result of execution.");
    }
}

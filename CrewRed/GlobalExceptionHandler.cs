using Cocona.Filters;

namespace CrewRed;

class GlobalExceptionHandler : CommandFilterAttribute
{
    public override async ValueTask<int> OnCommandExecutionAsync(CoconaCommandExecutingContext ctx, CommandExecutionDelegate next)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception occurred: {0}", ex.Message);
        }
    
        return 1;
    }
}
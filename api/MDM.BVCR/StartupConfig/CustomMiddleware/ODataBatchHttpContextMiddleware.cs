namespace MDM.BVCR.StartupConfig.CustomMiddleware;

public class ODataBatchHttpContextMiddleware(RequestDelegate next, IHttpContextAccessor httpAccessor)
{
    public async Task InvokeAsync(HttpContext context)
    {
        httpAccessor.HttpContext ??= context;

        await next(context);
    }
}
namespace WebGallery.Middleware;

public class ExceptionMiddleware(RequestDelegate _next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

        }
        catch (Exception)
        {
            //await context.Response.WriteAsync(ex.Message);
            context.Response.Redirect("/Home/Error");
        }
    }
}

public static class RegisterMiddleware
{
    public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder appBuilder)
    {
        return appBuilder.UseMiddleware<ExceptionMiddleware>();
    }
}
using Serilog;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DemoVS
{
    public class TemplateMiddleware
    {

        private readonly RequestDelegate _next;

        public TemplateMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {

            // faz algo antes


            // Chama o próximo middleware no pipeline
            await _next(httpContext); // como é um delegate volta depois...


            // faz algo depois

        }

    }

    public class LogTempoMiddleware
    {

        private readonly RequestDelegate _next;

        public LogTempoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {

            // faz algo antes
            var sw = Stopwatch.StartNew();

            // Chama o próxi mo middleware no pipeline
            await _next(httpContext); // como é um delegate volta depois...

            sw.Stop();

            Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
            Log.Information($"A execução demorou {sw.Elapsed.TotalMilliseconds}ms ({sw.Elapsed.TotalSeconds} segundos)");

            // faz algo depois

        }

    }


    // exemplos de extension methods para adicionar middlewares e serviços
    public static class SerilogExtensions
    {

        public static void AddSerilog(this WebApplicationBuilder builder)
        {

            builder.Host.UseSerilog();

        }

    }

    public static class LogTempoMiddlewareExtensions
    {
       
        public static void UseLogTempo(this WebApplication app)
        {
            app.UseMiddleware<LogTempoMiddleware>();
        }

    }

}

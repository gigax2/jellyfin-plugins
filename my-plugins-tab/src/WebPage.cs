using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace Jellyfin.Plugin.MyPluginsTab
{
    // Adds tab.js to the page of Jellyfin's web app. Jellyfin's own files stay as they are.
    public sealed class WebPage : IStartupFilter
    {
        private static readonly string _script = "<script>" + ReadScript() + "</script>";

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(AddScript);
            next(app);
        };

        private static async Task AddScript(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            if (!HttpMethods.IsGet(context.Request.Method)
                || !(path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase) || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase)))
            {
                await next(context).ConfigureAwait(false);
                return;
            }

            // Ask for the whole page, not compressed, even if the browser already has it.
            context.Request.Headers.Remove(HeaderNames.AcceptEncoding);
            context.Request.Headers.Remove(HeaderNames.IfNoneMatch);
            context.Request.Headers.Remove(HeaderNames.IfModifiedSince);
            context.Request.Headers.Remove(HeaderNames.Range);

            var response = context.Response;
            var browser = response.Body;
            using var buffer = new MemoryStream();
            response.Body = buffer;
            try
            {
                await next(context).ConfigureAwait(false);
            }
            finally
            {
                response.Body = browser;
            }

            var page = buffer.ToArray();
            if (response.StatusCode == StatusCodes.Status200OK && !response.HasStarted)
            {
                var html = Encoding.UTF8.GetString(page);
                var end = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
                if (end >= 0)
                {
                    page = Encoding.UTF8.GetBytes(html.Insert(end, _script));
                    response.ContentLength = page.Length;

                    // These belong to Jellyfin's file. With them, the browser would keep the page after the plugin is gone.
                    response.Headers.Remove(HeaderNames.ETag);
                    response.Headers.Remove(HeaderNames.LastModified);
                }
            }

            await browser.WriteAsync(page, context.RequestAborted).ConfigureAwait(false);
        }

        private static string ReadScript()
        {
            using var stream = typeof(WebPage).Assembly.GetManifestResourceStream("tab.js")!;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}

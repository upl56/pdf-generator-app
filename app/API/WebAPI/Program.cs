using WebAPI.Services;
using System.Text;
using Microsoft.Extensions.Options;

namespace WebAPI
{

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 250 * 1024 * 1024); // 250MB
            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 250 * 1024 * 1024;
            });



            // For PDF export
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddCors(p => p.AddPolicy("corsapp", policy =>
            {
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            }));

            builder.Services.AddControllers();

            builder.Services.AddMemoryCache();

            builder.Services.AddHttpClient("default", client =>
            {
                client.DefaultRequestHeaders.Add("User-Agent", "TEST");
            });

            builder.Services.AddScoped<IPdfService, PdfService>();

            var app = builder.Build();

            app.UseCors("corsapp");
            app.UseHttpsRedirection();

            app.MapControllers();

            app.Run();
        }
    }
}

public partial class Program { }

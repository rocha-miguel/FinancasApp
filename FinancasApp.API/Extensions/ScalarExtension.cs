using Scalar.AspNetCore;

namespace FinancasApp.API.Extensions {
    public static class ScalarExtension {
        public static WebApplication UseScalarConfig(this WebApplication app) {
            app.MapScalarApiReference("/scalar", options => {
                options
                    .WithTitle("FinancasApp API | Miguel Rocha")
                    .WithTheme(ScalarTheme.DeepSpace)
                    .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
                    .AddDocument("v1", "FinancasApp API v1")
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                    .AddPreferredSecuritySchemes("Bearer");
            });

            return app;
        }
    }
}
using Microsoft.OpenApi;

namespace FinancasApp.API.Extensions {
    public static class SwaggerExtension {
        public static IServiceCollection AddSwaggerConfig(this IServiceCollection services) {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options => {
                options.SwaggerDoc("v1", new OpenApiInfo {
                    Title = "FinancasApp",
                    Version = "v1",
                    Description = "API para gerenciamento financeiro, permitindo o controle de receitas, despesas, categorias, usuários e autenticação segura com JWT.",
                    Contact = new OpenApiContact {
                        Name = "Miguel Rocha",
                        Url = new Uri("https://github.com/rocha-miguel")
                    }
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
                    Name = "Authorization",
                    Description = "Informe o token JWT no formato: Bearer {seu_token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                options.AddSecurityRequirement(document => {
                    var securityScheme = new OpenApiSecuritySchemeReference("Bearer", document);

                    var securityRequirement = new OpenApiSecurityRequirement {
                        [securityScheme] = new List<string>()
                    };

                    return securityRequirement;
                });
            });

            return services;
        }

        public static WebApplication UseSwaggerConfig(this WebApplication app) {
            app.UseSwagger();

            app.UseSwaggerUI(options => {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "FinancasApp API v1");
            });

            return app;
        }
    }
}
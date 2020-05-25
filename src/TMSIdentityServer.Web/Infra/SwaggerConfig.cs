using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TMSIdentityServer.Web.Infra
{
    public static class SwaggerConfig
    {
        public static IServiceCollection ConfigureSwagger(this IServiceCollection services)
        {
            services.AddVersionedApiExplorer(config =>
            {
                config.GroupNameFormat = "V";
                config.SubstituteApiVersionInUrl = true;
            });
            services.AddApiVersioning(config =>
            {
                config.AssumeDefaultVersionWhenUnspecified = true;
                config.DefaultApiVersion = new ApiVersion(1, 0);
                config.ReportApiVersions = true;
            });

            var apiVersionDescProvider = services.BuildServiceProvider().GetService<IApiVersionDescriptionProvider>();

            services.AddSwaggerGen(s =>
            {
                foreach (var desc in apiVersionDescProvider.ApiVersionDescriptions)
                {
                    s.CustomOperationIds(GetOperationId);
                    s.DocInclusionPredicate(DocumentIncluder);
                    s.TagActionsBy(GetTags);
                    s.SwaggerDoc($"IdentityServerAPISpecV{desc.ApiVersion.MajorVersion}", new OpenApiInfo
                    {
                        Title = "IdentityServer APIs",
                        Version = desc.ApiVersion.ToString(),
                        Description = "Ticketing System Id Server.",
                        Contact = new OpenApiContact
                        {
                            Name = "API Team",
                            Email = "help@t-rnd.com",
                            Url = new Uri("https://t-rnd.com/")
                        }
                    });
                }

                s.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        In = ParameterLocation.Header,
                        Description = "Please enter JWT with Bearer into field",
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey
                    });
                
                s.AddSecurityRequirement(new OpenApiSecurityRequirement {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });

                // Set the comments path for the Swagger JSON and UI.
                var xmlPath = Path.Combine(AppContext.BaseDirectory, "TMSIdentityServer.Web.xml");

                s.IncludeXmlComments(xmlPath);
            });

            services.AddSwaggerGenNewtonsoftSupport();

            return services;
        }
        private static bool DocumentIncluder(string docName, ApiDescription apiDescription)
        {

            var actionApiVersionModel = apiDescription.ActionDescriptor.GetApiVersionModel(ApiVersionMapping.Explicit | ApiVersionMapping.Implicit);
            
            if (actionApiVersionModel.DeclaredApiVersions.Any())
                return actionApiVersionModel.DeclaredApiVersions.Any(v => $"IdentityServerAPISpecV{v.MajorVersion.ToString()}" == docName);
            else
                return actionApiVersionModel.ImplementedApiVersions.Any(v => $"IdentityServerAPISpecV{v.MajorVersion.ToString()}" == docName);

        }

        private static string[] GetTags(ApiDescription api)
        {
            if (!api.TryGetMethodInfo(out _))
                return null;

            var path = api.RelativePath;

            if (path.Contains("/Admin/"))
                return new[] { "Admin: " + ((Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor)api.ActionDescriptor).ControllerName };

            if (path.Contains("/User/"))
                return new[] { "User: " + ((Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor)api.ActionDescriptor).ControllerName };

            if (path.Contains("/Store/"))
                return new[] { "Store: " + ((Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor)api.ActionDescriptor).ControllerName };
            
            // Default to the 'Public' group
            return new[] { "Public: " + ((Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor)api.ActionDescriptor).ControllerName };
        }


        private static string GetOperationId(ApiDescription api)
        {
            if (!api.TryGetMethodInfo(out var methodInfo))
                return null;

            var path = api.RelativePath;

            if (path.Contains("/Admin/"))
                return methodInfo.Name;

            if (path.Contains("/User/"))
                return methodInfo.Name;

            // Default to the 'Public' group
            return methodInfo.Name;
        }


        public static IApplicationBuilder ConfigureSwagger(this IApplicationBuilder app, IApiVersionDescriptionProvider apiVersionDescriptionProvider)
        {
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger(c =>
            {
                c.PreSerializeFilters.Add((swagger, httpReq) =>
                {
                    swagger.Servers = new List<OpenApiServer> { new OpenApiServer { Url = $"{httpReq.Scheme}://{httpReq.Host.Value}" } };
                });
            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = "swagger";
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
                c.DisplayOperationId();
                foreach (var desc in apiVersionDescriptionProvider.ApiVersionDescriptions)
                {
                    c.SwaggerEndpoint($"/swagger/IdentityServerAPISpecV{desc.ApiVersion.MajorVersion}/swagger.json", "IdentityServer APIs");
                }
            });

            return app;
        }
    }
}
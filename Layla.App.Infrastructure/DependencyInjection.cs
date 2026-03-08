using Layla.App.Infrastructure.Http;
using Layla.App.Infrastructure.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layla.App.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string baseUrl)
        {
            services
                .AddTransient<LoggingHandler>()
                .AddTransient<ApiAuthHandler>()
                .AddHttpClient<IApiClient, ApiClient>(client =>
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                })
                .AddHttpMessageHandler<ApiAuthHandler>()   // أولاً — يضيف التوكن
                .AddHttpMessageHandler<LoggingHandler>(); // ثانياً — يسجل الطلب

             return services;
            // في المشروع الرئيسي (Program.cs) — سطر واحد فقط
            //builder.Services.AddInfrastructure(builder.Configuration["Api:BaseUrl"]!);
        }
    }
}

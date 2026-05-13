using CurrencyConverter.Currency;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace XamarinConverter.DependencyInjection
{
    internal static class ServiceConfiguration
    {
        public static void ConfigureServices(this ServiceCollection services)
        {
            // HttpClientProvider
            services.AddSingleton(new HttpClient());

            // DataLoader
            services.AddSingleton<IDataLoader, DataLoader>();

            // MemoryCacheService
            services.AddSingleton<ICurrencyCache, MemoryCacheService>();

            // CurrencyService
            services.AddSingleton<ICurrencyService, CurrencyService>();

            // ConverterService
            services.AddSingleton<IConverterService, ConverterService>();
        }
    }
}

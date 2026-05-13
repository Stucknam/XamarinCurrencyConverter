using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace CurrencyConverter.Application.Currency
{
    public interface IHttpClientProvider
    {
        HttpClient CreateClient();
    }
    internal class HttpClientProvider
    {
    }
}

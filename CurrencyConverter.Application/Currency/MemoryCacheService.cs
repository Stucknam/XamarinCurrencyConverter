using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Currency
{
    public interface ICurrencyCache
    {
        bool TryGet(DateTime date, out ValCurs data);
        void Set(DateTime date, ValCurs data);

    }
    /// <summary>
    /// Сервис кэширования данных о курсах валют
    /// </summary>
    public class MemoryCacheService:ICurrencyCache
    {
            private readonly Dictionary<DateTime, ValCurs> _cache = new Dictionary<DateTime, ValCurs>();

            public bool TryGet(DateTime date, out ValCurs data)
            {
                return _cache.TryGetValue(date.Date, out data);
            }

            public void Set(DateTime date, ValCurs data)
            {
                _cache[date.Date] = data;
            }

    }
}

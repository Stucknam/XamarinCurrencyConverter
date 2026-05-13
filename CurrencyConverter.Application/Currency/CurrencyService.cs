using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CurrencyConverter.Currency
{
    public interface ICurrencyService
    {
        Task<ValCurs> GetRates(DateTime date);
        Task<ValCursValute> GetCurrency(DateTime date, string charCode);

        Task<List<string>> GetCharCodes(DateTime date);
        IEnumerable<ValCursValute> SortByName(ValCurs data);
        IEnumerable<ValCursValute> SortByValue(ValCurs data);
    }
    /// <summary>
    /// Сервис работы с данными. Включает в себя загрузку данных и кэширование
    /// </summary>
    public class CurrencyService:ICurrencyService
    {
        private readonly IDataLoader _dataLoader;
        private readonly ICurrencyCache _cache;
        public CurrencyService(IDataLoader dataLoader, ICurrencyCache cache )
        {
            _dataLoader = dataLoader;
            _cache = cache;
        }
        /// <summary>
        /// Получение курсов валют на выбранную дату
        /// </summary>
        /// <param name="date">Дата для которой нужно получить курсы валют</param>
        /// <returns></returns>
        public async Task<ValCurs> GetRates(DateTime date)
        {
            if (_cache.TryGet(date, out ValCurs data))
            {
                return data;
            }
            else
            {
                data = await _dataLoader.LoadCurrencyRates(date);
                _cache.Set(date, data);
                return data;
            }
        }
        /// <summary>
        /// Получение данных по валюте на определенную дату
        /// </summary>
        /// <param name="date">Дата</param>
        /// <param name="charCode">Буквенный код валюты</param>
        /// <returns></returns>
        public async Task<ValCursValute> GetCurrency(DateTime date, string charCode)
        {
            var data = await GetRates(date);
            return data.Valute.FirstOrDefault(v => v.CharCode.Equals(charCode, StringComparison.OrdinalIgnoreCase));
        }
        /// <summary>
        /// Получение списка доступных валют на определенную дату
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<string>> GetCharCodes(DateTime date)
        {
            var data = await GetRates(date);
            return data.Valute.Select(v => $"{v.CharCode} - {v.Name}").ToList();
        }

        public IEnumerable<ValCursValute> SortByName(ValCurs data)
        {
            return data.Valute.OrderBy(v => v.Name);
        }

        public IEnumerable<ValCursValute> SortByValue(ValCurs data)
        {
            return data.Valute.OrderBy(v => v.Value);
        }

    }
}

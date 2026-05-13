using CurrencyConverter.Currency;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace XamarinConverter
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ICurrencyService _currencyService;
        private readonly IConverterService _converterService;

        public MainViewModel(
            ICurrencyService currencyService,
            IConverterService converterService)
        {
            _currencyService = currencyService;
            _converterService = converterService;

            // Инициализация списка валют
            LoadCharCodesCommand = new Command(async () =>
            {
                var codes = await _currencyService.GetCharCodes(DateTime.Now.Date);
                if (!codes.Contains("RUB"))
                    codes.Insert(0, "RUB - Российский рубль");
                CharCodes = codes;


              
            });

            ConvertCommand = new Command(async () =>
            {
                await ConvertAsync();
            });

            // Загружаем валюты при старте
            LoadCharCodesCommand.Execute(null);
        }

        // -----------------------------
        // Свойства для UI
        // -----------------------------

        private List<string> _charCodes;
        public List<string> CharCodes
        {
            get => _charCodes;
            set { _charCodes = value; OnPropertyChanged(); }
        }

        public string Amount { get; set; }
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }

        private string _result = "Результат конвертации";
        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(); }
        }

        // -----------------------------
        // Команды
        // -----------------------------

        public ICommand LoadCharCodesCommand { get; }
        public ICommand ConvertCommand { get; }

        // -----------------------------
        // Логика конвертации
        // -----------------------------

        private async Task ConvertAsync()
        {
            if (string.IsNullOrWhiteSpace(FromCurrency) ||
                string.IsNullOrWhiteSpace(ToCurrency))
            {
                Result = "Выберите валюты";
                return;
            }

            decimal amount;
            if (!decimal.TryParse(Amount, out amount))
            {
                Result = "Некорректная сумма";
                return;
            }

            var date = DateTime.Now.Date;

            // RUB в данных нет — она "виртуальная"
            var isFromRub = FromCurrency.Substring(0, 3) == "RUB";
            var isToRub = ToCurrency.Substring(0, 3) == "RUB";

            ValCursValute from = null;
            ValCursValute to = null;

            // Загружаем только то, что реально нужно

            if (!isFromRub)
                from = await _currencyService.GetCurrency(date, FromCurrency.Substring(0, 3));

            if (!isToRub)
                to = await _currencyService.GetCurrency(date, ToCurrency.Substring(0, 3));

            if (!isFromRub && from == null ||
                !isToRub && to == null)
            {
                Result = "Ошибка загрузки валют";
                return;
            }

            decimal result;

            // RUB → RUB
            if (isFromRub && isToRub)
            {
                result = amount;
            }
            // RUB → X
            else if (isFromRub && !isToRub)
            {
                var toRate = ParceDecimal(to.VunitRate);
                result = _converterService.FormRubles(amount, toRate);
            }
            // X → RUB
            else if (!isFromRub && isToRub)
            {
                var fromRate = ParceDecimal(from.VunitRate);
                result = _converterService.ToRubles(amount, fromRate);
            }
            // X → Y
            else
            {
                var fromRate = ParceDecimal(from.VunitRate);
                var toRate = ParceDecimal(to.VunitRate);
                result = _converterService.Convert(amount, fromRate, toRate);
            }

            Result = $"{result:F2} {ToCurrency}";
        }


        // -----------------------------
        // INotifyPropertyChanged
        // -----------------------------

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    

        private static decimal ParceDecimal(string value)
        {
            decimal result;
            // Убираем пробелы и заменяем запятую на точку
            var cleaned = value.Replace(" ", "").Replace(",", ".");
            decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result);
            return result;
        }
    }

}

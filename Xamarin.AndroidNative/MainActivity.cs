using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using CurrencyConverter.Application;
using CurrencyConverter.Currency;
using Google.Android.Material.Snackbar;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Android.Net;


namespace Xamarin.AndroidNative
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        private ICurrencyService _currencyService;
        private IConverterService _converterService;

        private List<string> _charCodes;

        protected override async void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            try
            {
                var context = Javax.Net.Ssl.SSLContext.GetInstance("TLSv1.2");
                context.Init(null, null, null);
                Javax.Net.Ssl.HttpsURLConnection.DefaultSSLSocketFactory = context.SocketFactory;
            }
            catch
            { }

                SetContentView(Resource.Layout.activity_main);

            // UI элементы
            var amountEdit = FindViewById<EditText>(Resource.Id.amountEdit);
            var fromSpinner = FindViewById<Spinner>(Resource.Id.fromSpinner);
            var toSpinner = FindViewById<Spinner>(Resource.Id.toSpinner);
            var convertButton = FindViewById<Button>(Resource.Id.convertButton);
            var resultText = FindViewById<TextView>(Resource.Id.resultText);

            // Инициализация сервисов
            _currencyService = new CurrencyService(new DataLoader(new HttpClient(new AndroidMessageHandler())), new MemoryCacheService());
            _converterService = new ConverterService();

            // Загружаем валюты
            await LoadCurrenciesAsync();

            // Привязываем валюты к Spinner
            var adapter = new ArrayAdapter<string>(
                this,
                Resource.Layout.support_simple_spinner_dropdown_item,
                _charCodes);

            adapter.SetDropDownViewResource(Resource.Layout.support_simple_spinner_dropdown_item);

            fromSpinner.Adapter = adapter;
            toSpinner.Adapter = adapter;

            // Обработчик кнопки
            convertButton.Click += async (s, e) =>
            {
                var amountText = amountEdit.Text;

                if (!decimal.TryParse(amountText, out var amount))
                {
                    resultText.Text = "Некорректная сумма";
                    return;
                }

                var from = _charCodes[fromSpinner.SelectedItemPosition];
                var to = _charCodes[toSpinner.SelectedItemPosition];

                var result = await ConvertAsync(amount, from, to);

                resultText.Text = result;
            };
        }

        private async Task LoadCurrenciesAsync()
        {
            _charCodes = await _currencyService.GetCharCodes(DateTime.Now.Date);

            if (!_charCodes.Contains("RUB"))
                _charCodes.Insert(0, "RUB - Российский рубль");
        }

        private async Task<string> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var date = DateTime.Now.Date;

            bool isFromRub = fromCurrency.StartsWith("RUB");
            bool isToRub = toCurrency.StartsWith("RUB");

            ValCursValute from = null;
            ValCursValute to = null;

            if (!isFromRub)
                from = await _currencyService.GetCurrency(date, fromCurrency.Substring(0, 3));

            if (!isToRub)
                to = await _currencyService.GetCurrency(date, toCurrency.Substring(0, 3));

            if (!isFromRub && from == null ||
                !isToRub && to == null)
                return "Ошибка загрузки валют";

            decimal result;

            if (isFromRub && isToRub)
            {
                result = amount;
            }
            else if (isFromRub)
            {
                var toRate = ParseDecimal(to.VunitRate);
                result = _converterService.FormRubles(amount, toRate);
            }
            else if (isToRub)
            {
                var fromRate = ParseDecimal(from.VunitRate);
                result = _converterService.ToRubles(amount, fromRate);
            }
            else
            {
                var fromRate = ParseDecimal(from.VunitRate);
                var toRate = ParseDecimal(to.VunitRate);
                result = _converterService.Convert(amount, fromRate, toRate);
            }

            return $"{result:F2} {toCurrency}";
        }

        private decimal ParseDecimal(string value)
        {
            var cleaned = value.Replace(" ", "").Replace(",", ".");
            decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var result);
            return result;
        }
    }
}

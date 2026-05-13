using Microsoft.Extensions.DependencyInjection;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinConverter.DependencyInjection;

namespace XamarinConverter
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; set; }
        public App()
        {
            

            InitializeComponent();

            var services = new ServiceCollection();

            services.ConfigureServices();

            services.AddTransient<MainViewModel>();

            Services = services.BuildServiceProvider();

            MainPage = new MainPage();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}

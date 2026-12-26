using CorrosionModel;
using WPFPlateModel.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WPFPlateModel.ViewModels;

namespace WPFPlateModel
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            Window entranceWindow = _serviceProvider.GetService<EntranceWindow>() ?? throw new Exception("Ошибка в конфигурации сервисов");
            entranceWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<PlateStateStorage>();
            services.AddSingleton<Func<MainWindow>>(sp => 
            () => sp.GetRequiredService<MainWindow>());
            services.AddSingleton<Func<PlateModel, MainViewModel>>( sp =>
            plate => ActivatorUtilities.CreateInstance<MainViewModel>(sp, plate));
            services.AddSingleton<Func<PlateModel, MainWindow>>(sp =>
            plate => ActivatorUtilities.CreateInstance<MainWindow>(sp, plate));
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            services.AddTransient<EntranceViewModel>();
            services.AddTransient<EntranceWindow>();
            services.AddTransient<GraphViewModel>();
            services.AddSingleton<Func<string, GraphViewModel>>(sp => 
            str => ActivatorUtilities.CreateInstance<GraphViewModel>(sp, str));
            services.AddSingleton<Func<string, GraphWindow>>(sp => 
            str => ActivatorUtilities.CreateInstance<GraphWindow>(sp, str));
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}

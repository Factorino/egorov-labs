using Contracts.ServiceContracts;
using Contracts.StoragesContracts;
using DatabaseImplement.Implements;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using Services.Services;
using System.Windows.Forms;

namespace WinForms
{
    internal static class Program
    {
        private static ServiceProvider? _serviceProvider;

        public static ServiceProvider? ServiceProvider => _serviceProvider;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            Application.Run(_serviceProvider.GetRequiredService<FormMain>());
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Логгер
            services.AddLogging(option =>
            {
                option.SetMinimumLevel(LogLevel.Information);
                option.AddNLog("nlog.config");
            });

            // IoC-контейнер, хранилища
            services.AddTransient<IDepartmentStorage, DepartmentStorage>();
            services.AddTransient<IDepartmentTypeStorage, DepartmentTypeStorage>();

            // IoC-контейнер, сервисы
            services.AddTransient<IDepartmentService, DepartmentService>();
            services.AddTransient<IDepartmentTypeService, DepartmentTypeService>();

            // IoC-контейнер, формочки
            services.AddTransient<FormVisualComponents>();
            services.AddTransient<FormNonVisualComponents>();
            services.AddTransient<FormMain>();
            services.AddTransient<FormDepartment>();
            services.AddTransient<FormDepartmentTypes>();

            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
    }
}
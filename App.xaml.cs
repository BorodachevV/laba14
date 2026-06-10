using laba9.Services;
using laba9.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using laba9.Data;

namespace laba9
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Создаем коллекцию сервисов
            var services = new ServiceCollection();

            // 2. Регистрируем сервисы
            // Singleton: один экземпляр на все время работы приложения.
            // DialogService не хранит состояние -> достаточно одного экземпляра.
            services.AddSingleton<IDialogService, DialogService>();

            // Singleton: NavigationService хранит состояние текущего экрана (CurrentViewModel)
            // и создаёт ViewModel через контейнер DI (ViewModel-First навигация).
            services.AddSingleton<INavigationService, NavigationService>();

            // IDbContextFactory — Singleton: фабрика живёт всё время приложения.
            // Короткоживущие ApplicationContext создаются в ViewModel через CreateDbContext()
            // внутри using на время одной операции (Read/Create/Update/Delete).
            var connectionString =
                "Server=(localdb)\\MSSQLLocalDB;Database=PhoneBookDB_Бородачев_2307г2;Trusted_Connection=True;TrustServerCertificate=True;";
            services.AddDbContextFactory<ApplicationContext>(
                options => options.UseSqlServer(connectionString));

            // Transient: экраны создаются заново при каждой навигации (NavigateTo<TViewModel>).
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<AboutViewModel>();
            services.AddTransient<ContactEditViewModel>();

            // Singleton: ViewModel оболочки существует ровно в одном экземпляре на всё приложение.
            services.AddSingleton<MainWindowViewModel>();

            // 4. Регистрируем Shell (главное окно)
            // Singleton: главное окно в приложении одно.
            // DataContext выставляем через DI (MainWindowViewModel).
            services.AddSingleton<MainWindow>(provider =>
            {
                var window = new MainWindow();
                window.DataContext = provider.GetRequiredService<MainWindowViewModel>();
                return window;
            });

            // 5. Строим провайдер сервисов (IoC-контейнер)
            var serviceProvider = services.BuildServiceProvider();

            // 6. Получаем главное окно из контейнера и показываем его
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }

}

using laba9.Core;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace laba9.Services
{
    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private object? _currentViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public object? CurrentViewModel
        {
            get => _currentViewModel;
            private set => Set(ref _currentViewModel, value);
        }

        public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
        {
            // 1. Получаем ViewModel из контейнера DI
            var vm = _serviceProvider.GetRequiredService<TViewModel>();

            // 2. Если ViewModel поддерживает прием параметров (опционально)
            if (vm is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo(parameter);
            }

            // 3. Обновляем CurrentViewModel. ContentControl подхватит изменение.
            CurrentViewModel = vm;
        }
    }
}


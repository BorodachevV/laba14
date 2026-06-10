namespace laba9.Services
{
    // Опциональный контракт: ViewModel может принять параметр при навигации.
    public interface INavigationAware
    {
        void OnNavigatedTo(object? parameter);
    }
}


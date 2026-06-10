using laba9.Core;
using laba9.Services;
using System.Windows.Input;

namespace laba9.ViewModels
{
    public class MainWindowViewModel
    {
        public INavigationService NavigationService { get; }

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public MainWindowViewModel(INavigationService navigation)
        {
            NavigationService = navigation;

            ShowContactsCommand = new RelayCommand(() => NavigationService.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(() => NavigationService.NavigateTo<AboutViewModel>());

            // Стартовый экран согласно методичке: открываем список контактов из конструктора Shell-VM.
            NavigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}


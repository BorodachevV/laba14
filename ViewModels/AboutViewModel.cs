using laba9.Core;

namespace laba9.ViewModels
{
    public class AboutViewModel : ObservableObject
    {
        public string Title => "О программе";
        public string AppName => "Телефонная книга";
        public string Description =>
            "Демонстрационное приложение с навигацией (Shell), IoC/DI и разделением Views/ViewModels.";
    }
}


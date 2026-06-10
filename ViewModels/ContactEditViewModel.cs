using laba9.Core;
using laba9.Data;
using laba9.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Input;

namespace laba9.ViewModels;

public class ContactEditViewModel : ObservableObject, INavigationAware
{
    private readonly INavigationService _navigation;
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;
    private readonly IDialogService _dialogService;

    private int _contactId;
    private string _editName = string.Empty;
    private string _editPhone = string.Empty;

    public string EditName
    {
        get => _editName;
        set => Set(ref _editName, value);
    }

    public string EditPhone
    {
        get => _editPhone;
        set => Set(ref _editPhone, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public ContactEditViewModel(
        INavigationService navigation,
        IDbContextFactory<ApplicationContext> contextFactory,
        IDialogService dialogService)
    {
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

        SaveCommand = new RelayCommand(SaveChanges);
        CancelCommand = new RelayCommand(() => _navigation.NavigateTo<ContactsListViewModel>());
    }

    public void OnNavigatedTo(object? parameter)
    {
        if (parameter is not Contact selected)
            return;

        // Отсоединённая копия данных для UI (контекст загрузки уже уничтожен).
        _contactId = selected.Id;
        _editName = selected.Name;
        _editPhone = selected.Phone;

        OnPropertyChanged(nameof(EditName));
        OnPropertyChanged(nameof(EditPhone));
    }

    private void SaveChanges()
    {
        if (!ContactValidator.IsValid(_editName, _editPhone, out var validationError))
        {
            _dialogService.ShowError(validationError, "Ошибка валидации");
            return;
        }

        try
        {
            // Fetch-Modify-Save: новый контекст на время сохранения.
            using var context = _contextFactory.CreateDbContext();

            var contactToUpdate = context.Contacts.Find(_contactId);
            if (contactToUpdate == null)
            {
                _dialogService.ShowError("Контакт не найден в базе данных.", "Редактирование");
                return;
            }

            contactToUpdate.Name = _editName.Trim();
            contactToUpdate.Phone = _editPhone.Trim();
            context.SaveChanges();

            _dialogService.ShowInfo("Изменения сохранены.", "Успех");
            _navigation.NavigateTo<ContactsListViewModel>();
        }
        catch (DbUpdateException ex)
        {
            _dialogService.ShowError(ex.InnerException?.Message ?? ex.Message, "Ошибка сохранения");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(ex.Message, "Ошибка сохранения");
        }
    }
}

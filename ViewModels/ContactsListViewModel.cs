using laba9.Core;
using laba9.Data;
using laba9.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace laba9.ViewModels;

public class ContactsListViewModel : ObservableObject
{
    private readonly IDialogService _dialogService;
    private readonly INavigationService _navigation;
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;
    private readonly List<Contact> _allContacts = [];

    public ObservableCollection<Contact> Contacts { get; }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    private string _phone = string.Empty;
    public string Phone
    {
        get => _phone;
        set => Set(ref _phone, value);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value))
                ApplyFilter();
        }
    }

    private Contact? _selectedContact;
    public Contact? SelectedContact
    {
        get => _selectedContact;
        set => Set(ref _selectedContact, value);
    }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditContactCommand { get; }

    public ContactsListViewModel(
        INavigationService navigation,
        IDialogService dialogService,
        IDbContextFactory<ApplicationContext> contextFactory)
    {
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        Contacts = new ObservableCollection<Contact>();

        AddCommand = new RelayCommand(AddContact, CanAddContact);
        DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        EditContactCommand = new RelayCommand<Contact>(EditContact, CanEditContact);

        LoadContactsFromDatabase();
    }

    private void LoadContactsFromDatabase()
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();

            _allContacts.Clear();
            _allContacts.AddRange(context.Contacts.AsNoTracking().ToList());
            ApplyFilter();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(ex.Message, "Ошибка чтения контактов из базы данных");
        }
    }

    private void ApplyFilter()
    {
        Contacts.Clear();

        IEnumerable<Contact> query = _allContacts;
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = _allContacts.Where(c =>
                c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var contact in query)
            Contacts.Add(contact);
    }

    private void AddContact()
    {
        if (_allContacts.Any(c => c.Phone == Phone))
        {
            _dialogService.ShowWarning($"Контакт с номером {Phone} уже существует!", "Отмена добавления");
            return;
        }

        if (!ContactValidator.IsValid(Name, Phone, out var validationError))
        {
            _dialogService.ShowError(validationError, "Ошибка валидации");
            return;
        }

        try
        {
            using var context = _contextFactory.CreateDbContext();

            var newContact = new Contact
            {
                Name = Name.Trim(),
                Phone = Phone.Trim()
            };

            context.Contacts.Add(newContact);
            context.SaveChanges();

            _allContacts.Add(newContact);
            ApplyFilter();

            Name = string.Empty;
            Phone = string.Empty;

            _dialogService.ShowInfo("Контакт успешно добавлен.", "Успех");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(ex.Message, "Ошибка сохранения в базу данных");
        }
    }

    private bool CanAddContact() =>
        !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);

    private void DeleteContact(Contact? contactToDelete)
    {
        if (contactToDelete == null)
            return;

        bool isConfirmed = _dialogService.ShowConfirmation(
            $"Вы действительно хотите удалить контакт '{contactToDelete.Name}'?",
            "Удаление контакта");

        if (!isConfirmed)
            return;

        try
        {
            using var context = _contextFactory.CreateDbContext();

            var entity = context.Contacts.Find(contactToDelete.Id);
            if (entity == null)
            {
                _dialogService.ShowError("Контакт не найден в базе данных.", "Удаление");
                return;
            }

            context.Contacts.Remove(entity);
            context.SaveChanges();

            _allContacts.RemoveAll(c => c.Id == contactToDelete.Id);
            ApplyFilter();

            if (SelectedContact?.Id == contactToDelete.Id)
                SelectedContact = null;

            _dialogService.ShowInfo("Контакт удалён.", "Успех");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(ex.Message, "Ошибка удаления из базы данных");
        }
    }

    private bool CanDeleteContact(Contact? contactToDelete) => contactToDelete != null;

    private void EditContact(Contact? contactToEdit)
    {
        if (contactToEdit == null)
            return;

        _navigation.NavigateTo<ContactEditViewModel>(contactToEdit);
    }

    private bool CanEditContact(Contact? contactToEdit) => contactToEdit != null;
}

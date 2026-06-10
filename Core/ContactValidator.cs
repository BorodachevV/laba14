using System.Text.RegularExpressions;

namespace laba9.Core;

public static class ContactValidator
{
    public static bool IsValid(string name, string phone, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errorMessage = "Имя контакта не может быть пустым.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            errorMessage = "Телефон не может быть пустым.";
            return false;
        }

        if (!Regex.IsMatch(phone, @"^(\+7\d{10}|\d{6,11})$"))
        {
            errorMessage = "Некорректный формат телефона (+7XXXXXXXXXX или 6–11 цифр).";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}

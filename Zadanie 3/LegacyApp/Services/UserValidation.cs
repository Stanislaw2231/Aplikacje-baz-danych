using System;

namespace LegacyApp.Services;
public interface IUserValidation
{
    bool IsValidUser(string firstName, string lastName, string email, DateTime dateOfBirth, out int age);
}

public class UserValidation : IUserValidation
{
    public bool IsValidUser(string firstName, string lastName, string email, DateTime dateOfBirth, out int age)
    {
        age = 0;

        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
        {
            return false;
        }

        if (!email.Contains("@") || !email.Contains("."))
        {
            return false;
        }

        var now = DateTime.Now;
        age = now.Year - dateOfBirth.Year;
        if (now.Month < dateOfBirth.Month || (now.Month == dateOfBirth.Month && now.Day < dateOfBirth.Day))
            age--;

        if (age < 21)
        {
            return false;
        }

        return true;
    }
}
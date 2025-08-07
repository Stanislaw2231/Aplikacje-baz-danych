using System;

namespace LegacyApp.Services
{
    public interface IUserCreditService
    {
        int GetCreditLimit(string lastName, DateTime dateOfBirth);
        void SetCreditLimit(User user);
    }
}
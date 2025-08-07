using System;
using System.Collections.Generic;
using System.Threading;

namespace LegacyApp.Services
{
    public class UserCreditService : IUserCreditService, IDisposable
    {
        private readonly Dictionary<string, int> _database = new Dictionary<string, int>
        {
            {"Kowalski", 200},
            {"Malewski", 20000},
            {"Smith", 10000},
            {"Doe", 3000},
            {"Kwiatkowski", 1000}
        };

        public int GetCreditLimit(string lastName, DateTime dateOfBirth)
        {
            int randomWaitingTime = new Random().Next(3000);
            Thread.Sleep(randomWaitingTime);

            if (_database.ContainsKey(lastName))
                return _database[lastName];

            throw new ArgumentException($"Client {lastName} does not exist");
        }

        public void SetCreditLimit(User user)
        {
            var clientType = user.Client.Type;

            if (clientType == ClientType.VeryImportant)
            {
                user.HasCreditLimit = false;
            }
            else
            {
                user.HasCreditLimit = true;
                int creditLimit = GetCreditLimit(user.LastName, user.DateOfBirth);

                if (clientType == ClientType.Important)
                {
                    creditLimit *= 2;
                }

                user.CreditLimit = creditLimit;
            }
        }

        public void Dispose()
        {
            // Dispose resources
        }
    }
}
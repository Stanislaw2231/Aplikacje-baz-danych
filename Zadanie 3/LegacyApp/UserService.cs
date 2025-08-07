using System;
using LegacyApp.Repositories;
using LegacyApp.Services;

namespace LegacyApp
{
    public class UserService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserCreditService _userCreditService;
        private readonly IUserValidation _userValidation;

        public UserService()
        {
            _clientRepository = new ClientRepository();
            _userRepository = new UserRepository();
            _userCreditService = new UserCreditService();
            _userValidation = new UserValidation();
        }

        public bool AddUser(string firstName, string lastName, string email, DateTime dateOfBirth, int clientId)
        {
            if (!_userValidation.IsValidUser(firstName, lastName, email, dateOfBirth, out int age))
            {
                return false;
            }

            var client = _clientRepository.GetById(clientId);

            var user = new User
            {
                Client = client,
                DateOfBirth = dateOfBirth,
                EmailAddress = email,
                FirstName = firstName,
                LastName = lastName
            };

            _userCreditService.SetCreditLimit(user);

            if (user.HasCreditLimit && user.CreditLimit < 500)
            {
                return false;
            }

            _userRepository.AddUser(user);
            return true;
        }

        
    }
}
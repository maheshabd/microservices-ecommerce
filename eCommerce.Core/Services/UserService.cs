using eCommerce.Core.Dtos;
using eCommerce.Core.Dtos.Enums;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;

        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }
        public async Task<AuthenticationResponse?> Login(LoginDto loginDto)
        {
             var res = await  userRepository.GetUserByLoginAndPassword(loginDto.email, loginDto.password);
            if (res == null) {
                return null;
            }

            return new AuthenticationResponse(res.UserId, res.PersonName, res.Email, res.Gender, "token", true);
        }

        public async Task<AuthenticationResponse?> Registration(RegistrationDto req)
        {
            var user = new ApplicationUser()
            {
                UserId = Guid.NewGuid(),
                PersonName = req.name,
                Password = req.password,
                Email = req.email,
                Gender = req.Gender.ToString()
            };
            var res = await userRepository.AddUser(user);
            if (res == null) 
            {
                return null;
            }

            return new AuthenticationResponse(res.UserId, res.PersonName, res.Email, res.Gender, "Token", true); 
        }
    }
}

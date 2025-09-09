using clothes_project.Model;
using Project.Core.Repositories;
using Project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService (IUserRepository userRepository)
        {
            _userRepository=userRepository;
        }
        public async Task<User> GetByUserNameAsync(string userName,string password)
        {
            return await _userRepository.GetByUserNameAsync(userName,password);

        }
        public async Task<User> AddUserAsync(User user)
        {
            if(await _userRepository.GetByUserNameAsync(user.UserName,user.Password)==null)
                return await _userRepository.AddUserAsync(user);
            return null;
        }
    }
}


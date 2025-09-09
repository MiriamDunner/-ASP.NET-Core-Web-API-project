using clothes_project.Model;
using Project.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; 
using System.Threading.Tasks;
namespace Project.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContex _dataContex;
        public UserRepository(DataContex dataContex)
        {
            _dataContex = dataContex;
        }

        public async Task<User> GetByUserNameAsync(string userName, string Password)
        {
            return await  _dataContex.user.FirstOrDefaultAsync(u=>u.UserName == userName&&u.Password==Password);

        }
        public async Task<User> AddUserAsync(User user)
        {
            await _dataContex.user.AddAsync(user);
            return user;
        }
    }
}



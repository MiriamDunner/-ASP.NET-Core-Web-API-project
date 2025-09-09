using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using clothes_project.Core.model;

namespace Project.Core.Repositories
{
    public interface ICoustomerRepositories
    {
        public Task<IEnumerable<Coustomer>> GetCoustomerAsync(); 
        public Task<Coustomer> GetCoustomerAsync(string id);
        public Task<Coustomer> AddCoustomerAsync(Coustomer coustomer);
        public Task UpdateCoustomerAsync(string id, Coustomer coustomer);
        public Task DeleteCoustomerAsync(string id);
       



       

    }
}


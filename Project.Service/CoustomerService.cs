using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Core.Repositories;
using Project.Core.Service;
using clothes_project.Core.model;
namespace Project.Service
{
  


    public class CoustomerService : ICoustomerService
    {
        private ICoustomerRepositories _CoustomerRepository;

        public CoustomerService(ICoustomerRepositories CoustomerRepository)
        {
            _CoustomerRepository = CoustomerRepository;
        }
      
      
      
        public async Task<IEnumerable<Coustomer>> GetCoustomerAsync()
        {
            return  await _CoustomerRepository.GetCoustomerAsync();
        }
        public async Task< Coustomer> GetCoustomerAsync(string id)
        {
            if (await IsExistAsync(id))
                return await _CoustomerRepository.GetCoustomerAsync(id);
            return null;
        }
        public async Task<Coustomer> AddCoustomerAsync(Coustomer coustomer)
        {
            if (await IsExistAsync(coustomer.Id))
            {
               await UpdateCoustomerAsync(coustomer.Id, coustomer);
                return coustomer;
            }
            await _CoustomerRepository.AddCoustomerAsync(coustomer);
            return coustomer;

        }
        public async Task UpdateCoustomerAsync(string id, Coustomer coustomer)
        {
            if (await IsExistAsync(id))
                await _CoustomerRepository.UpdateCoustomerAsync(id, coustomer);
            else
                _CoustomerRepository.AddCoustomerAsync(coustomer);
        }   

        public async Task<bool> DeleteCoustomerAsync(string id)
        {
            if ( await IsExistAsync(id))
            {
              await  _CoustomerRepository.DeleteCoustomerAsync(id);
                return true;
            }
            return false;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            var coustomer =await _CoustomerRepository.GetCoustomerAsync();
            var exist = coustomer.Any(  coustomer => coustomer.Id == id);
            return exist;
        }

       
       
    }
}


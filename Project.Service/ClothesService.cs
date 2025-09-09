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
    public class ClothesService : IClothesService
    {
        private readonly IClothesRepositories _clothesRepositories;
        public ClothesService(IClothesRepositories clothesRepositories)
        {
            _clothesRepositories = clothesRepositories;
        }

        public async Task <IEnumerable<Clothes>> GetClothesAsync()
        {
            return await _clothesRepositories.GetClothesAsync();
        }



            public async Task<Clothes> GetClothesAsync(int code)
        {
            if (await IsExistAsync(code)) 
                return await _clothesRepositories.GetClothesAsync(code);
            return null;
        }

        public async Task<Clothes>  AddClothesAsync(Clothes clothesi)
        {
            if (await IsExistAsync(clothesi.code))
            {
                await UpdateClothesAsync(clothesi.code, clothesi);
                return clothesi;
            }
         return await _clothesRepositories.AddClothesAsync(clothesi);
           
        }



        public async Task UpdateClothesAsync(int code, Clothes clothesi)
        {
            if (await IsExistAsync(code))
                await _clothesRepositories.UpdateClothesAsync(code, clothesi);
            else
                await _clothesRepositories.AddClothesAsync(clothesi);

        }
        public async Task<bool> DeleteAsync(int code)
        {
            if (await IsExistAsync(code))
            {
               await _clothesRepositories.deleteAsync(code);
                return true;
            }
            return false;
        }
        public async Task<bool> IsExistAsync(int code)
        {
            var clothesList = await _clothesRepositories.GetClothesAsync();
            return clothesList.Any(c => c.code == code);
        }
    }
}




       
   

      
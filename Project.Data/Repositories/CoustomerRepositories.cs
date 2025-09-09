using Project.Core.Repositories;
using clothes_project.Core.model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Project.Data.Repositories
{

    public class CoustomerRepositories : ICoustomerRepositories
    {
        private readonly DataContex _context;
        public CoustomerRepositories(DataContex contex)
        {
            _context = contex;
        }


     

        public async Task<IEnumerable<Coustomer>>GetCoustomerAsync()
        {
            return await _context.coustomer.ToListAsync();
        }
        public  async Task< Coustomer> GetCoustomerAsync(string id)
        {
            return await _context.coustomer.FirstOrDefaultAsync(e => e.Id.Equals(id));
        }

        public async Task< Coustomer> AddCoustomerAsync(Coustomer coustomer)
        {

            await _context.coustomer.AddAsync(coustomer);
            await _context.SaveChangesAsync();
            return coustomer;
        }







        public async Task UpdateCoustomerAsync(string id, Coustomer coustomer)
        {
            var existingCustomer = await GetCoustomerAsync(id);
            if (existingCustomer != null)
            {
                existingCustomer.Name = coustomer.Name;
                existingCustomer.Address = coustomer.Address;
                existingCustomer.Phone = coustomer.Phone;
                await _context.SaveChangesAsync();
            }

        }

        public async Task DeleteCoustomerAsync(string id)
        {

            var customer = await GetCoustomerAsync(id);
            if (customer != null)
            {
                _context.coustomer.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }
    }
}





    
       
      
   
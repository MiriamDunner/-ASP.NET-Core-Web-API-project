using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using clothes_project.Core.model;

namespace Project.Core.Service
{
    public interface ITurnService
    {
        public Task<IEnumerable<Turn>> GetTurnAsync();
        public Task< Turn> GetTurnAsync(int id);
        public Task< Turn> AddTurnAsync(Turn turn);
        public Task <Turn> UpdateTurnAsync(int status, Turn queue);
        public Task DeleteTurnAsync(int status, Turn turn);
     
    }
}

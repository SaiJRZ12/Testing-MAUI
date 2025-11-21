using ProfersorCRUDApp.Resources.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfersorCRUDApp.Resources.Services
{
    public class DataBaseService
    {
        private readonly SQLiteAsyncConnection _database;
        public DataBaseService(string dbPatch)
        {
            _database = new SQLiteAsyncConnection(dbPatch);
            _database.CreateTableAsync<Profesor>().Wait();
        }

        public Task<List<Profesor>> GetProfesoresAsync()
        {
            return _database.Table<Profesor>().ToListAsync();
        }

        public Task<Profesor> GetProfesorAsync(int id)
        {
            return _database.Table<Profesor>().FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task<int> SaveProfesorAsync(Profesor profesor)
        {
            if (profesor.Id != 0)
            {
                return _database.UpdateAsync(profesor);
            }
            else
            {
                return _database.InsertAsync(profesor);
            }

        }

        public Task<int> DeleteProfesorAsync(Profesor profesor)
        {
            return _database.DeleteAsync(profesor);
        }
    }
}

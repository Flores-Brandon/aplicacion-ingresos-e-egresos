    using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace aplicacion_ingresos_e_egresos.Models
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db; // El '?' quita el error de NULL

        async Task Init()
        {
            if (_db is not null) return;

            var rutaBaseDatos = Path.Combine(FileSystem.AppDataDirectory, "MisFinanzas.db3");
            _db = new SQLiteAsyncConnection(rutaBaseDatos);

            await _db.CreateTableAsync<Categoria>();
            await _db.CreateTableAsync<Transaccion>();
        }

        // Asegúrate de que el nombre sea EXACTAMENTE este
        public async Task<List<Transaccion>> GetTransaccionesAsync()
        {
            await Init();
            return await _db!.Table<Transaccion>().ToListAsync(); // El '!' asegura que _db no es nulo aquí
        }

        public async Task<int> SaveTransaccionAsync(Transaccion item)
        {
            await Init();
            if (item.Id != 0)
                return await _db!.UpdateAsync(item);
            else
                return await _db!.InsertAsync(item);
        }

        // Método para borrar la última transacción registrada
        public async Task<bool> BorrarUltimaTransaccionAsync()
        {
            await Init();

            // 1. Buscamos la última (ordenada por ID descendente)
            var ultima = await _db!.Table<Transaccion>().OrderByDescending(t => t.Id).FirstOrDefaultAsync();

            // 2. Si existe algo, lo borramos
            if (ultima != null)
            {
                await _db.DeleteAsync(ultima);
                return true; // Se borró con éxito
            }

            return false; // No había nada que borrar
        }
    }
}
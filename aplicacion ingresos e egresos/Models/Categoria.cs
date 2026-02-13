using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
namespace aplicacion_ingresos_e_egresos.Models
{
    public class Categoria
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Icono { get; set; } = string.Empty;
    }
}

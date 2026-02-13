using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace aplicacion_ingresos_e_egresos.Models
{
    public class Transaccion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public double Monto { get; set; }
        public string Concepto { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }

        [Indexed] // Esto acelera las búsquedas por categoría
        public int CategoriaId { get; set; }
    }
}

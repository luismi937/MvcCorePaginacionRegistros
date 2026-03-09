using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCorePaginacionRegistros.Models
{
    /// <summary>
    /// Modelo que representa un departamento en la base de datos
    /// Mapeado a la tabla DEPT de SQL Server
    /// Usado en las vistas del menú de departamentos con navegación de empleados
    /// </summary>
    [Table("DEPT")]
    public class Departamento
    {
        /// <summary>
        /// Identificador único del departamento
        /// Corresponde a la columna DEPT_NO en la base de datos
        /// Valores ejemplo: 10 (CONTABILIDAD), 20 (INVESTIGACION), 30 (VENTAS), 
        ///                   40 (PRODUCCION), 50 (INFORMATICA)
        /// </summary>
        [Key]
        [Column("DEPT_NO")]
        public int IdDepartamento { get; set; }

        /// <summary>
        /// Nombre del departamento
        /// Ejemplos: CONTABILIDAD, INVESTIGACION, VENTAS, PRODUCCION, INFORMATICA
        /// </summary>
        [Column("DNOMBRE")]
        public string Nombre { get; set; }

        /// <summary>
        /// Localidad o ubicación física del departamento
        /// </summary>
        [Column("LOC")]
        public string Localidad { get; set; }
    }
}
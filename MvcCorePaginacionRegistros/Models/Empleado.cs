using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCorePaginacionRegistros.Models
{
    /// <summary>
    /// Modelo que representa un empleado en la base de datos
    /// Mapeado a la tabla EMP de SQL Server
    /// NOTA IMPORTANTE: El campo Salario se cambió de decimal a int para coincidir 
    /// con el tipo de dato en la base de datos y evitar errores de conversión
    /// </summary>
    [Table("EMP")]
    public class Empleado
    {
        /// <summary>
        /// Identificador único del empleado
        /// Corresponde a la columna EMP_NO en la base de datos
        /// </summary>
        [Key]
        [Column("EMP_NO")]
        public int IdEmpleado { get; set; }

        /// <summary>
        /// Apellido del empleado
        /// Usado para ordenar alfabéticamente en las consultas de paginación
        /// </summary>
        [Column("APELLIDO")]
        public string Apellido { get; set; }

        /// <summary>
        /// Oficio o cargo del empleado
        /// Ejemplos: VENDEDOR, EMPLEADO, ANALISTA, DIRECTOR, PRESIDENTE
        /// </summary>
        [Column("OFICIO")]
        public string Oficio { get; set; }

        /// <summary>
        /// Salario del empleado
        /// CAMBIO IMPORTANTE: Tipo cambiado de decimal a int para coincidir con SQL Server
        /// Esto resuelve el error: "Unable to cast object of type 'System.Int32' to type 'System.Decimal'"
        /// </summary>
        [Column("SALARIO")]
        public int Salario { get; set; }

        /// <summary>
        /// ID del departamento al que pertenece el empleado
        /// Clave foránea a la tabla DEPT
        /// </summary>
        [Column("DEPT_NO")]
        public int IdDepartamento { get; set; }
    }
}

namespace MvcCorePaginacionRegistros.Models
{
    /// <summary>
    /// Modelo de vista que encapsula la información de empleados filtrados por oficio
    /// Usado para la paginación con filtro por oficio, contiene tanto la lista de empleados
    /// como el número total de registros que coinciden con el filtro
    /// </summary>
    public class ModelEmpleadoOficio
    {
        /// <summary>
        /// Lista de empleados que coinciden con el oficio especificado
        /// Representa una página de resultados (3 empleados por página)
        /// </summary>
        public List<Empleado> Empleados { get; set; }

        /// <summary>
        /// Número total de empleados que tienen el oficio especificado
        /// Usado para generar los enlaces de paginación en la vista
        /// Este valor se obtiene del parámetro de salida del Stored Procedure
        /// </summary>
        public int NumeroRegistros { get; set; }
    }
}

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcCorePaginacionRegistros.Data;
using MvcCorePaginacionRegistros.Models;

namespace MvcCorePaginacionRegistros.Repositories
{
    #region VIEWS AND PROCEDURES
    //create or alter view V_DEPARTAMENTOS_INDIVIDUAL
    //as
    //    select cast(
    //    ROW_NUMBER() over (order by DEPT_NO) as int) 
    //    as POSICION, DEPT_NO, DNOMBRE,LOC
    //    from  DEPT
    //go

    //create view V_GRUPO_EMPLEADOS
    //as
    //    select cast(ROW_NUMBER() over (order by APELLIDO) as int)
    //    as POSICION, EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    //    from EMP
    //go

    //create procedure SP_GRUPO_DEPARTAMENTOS
    //(@posicion int)
    //as
    //    select DEPT_NO, DNOMBRE, LOC from V_DEPARTAMENTOS_INDIVIDUAL
    //    where POSICION >= @posicion and POSICION < (@posicion + 2)
    //go

    //create procedure SP_GRUPO_EMPLEADOS
    //(@posicion int)
    //as
    //    select EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    //    from V_GRUPO_EMPLEADOS
    //    where POSICION >= @posicion and POSICION < (@posicion + 3)
    //go

    //create procedure SP_GRUPO_EMPLEADOS_OFICIO
    //(@posicion int, @oficio nvarchar(50)) 
    //as
    //    select* from
    //    (select cast(row_number() over (order by APELLIDO) as int) as POSICION,
    //            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    //     from EMP
    //     where OFICIO = @oficio) QUERY
    //    where QUERY.POSICION >= @posicion
    //      and QUERY.POSICION<@posicion + 3
    //go

    //alter PROCEDURE SP_GRUPO_EMPLEADOS_OFICIO
    //(@posicion INT, @oficio NVARCHAR(50), @registros int out) 
    //AS
    //--Almacenamos el numero de los registros filtrados
    //    select @registros = count(EMP_NO) from EMP
    //    where OFICIO = @oficio

    //    SELECT* FROM
    //    (SELECT CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS INT) AS POSICION,
    //            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    //     FROM EMP
    //     WHERE OFICIO = @oficio) QUERY
    //    WHERE QUERY.POSICION >= @posicion
    //      AND QUERY.POSICION<@posicion + 3
    //GO

    // STORED PROCEDURE PARA PAGINACIÓN DE EMPLEADOS POR DEPARTAMENTO
    // Este procedimiento obtiene un empleado específico de un departamento según su posición
    // Parámetros:
    //   @idDepartamento: ID del departamento a consultar
    //   @posicion: Posición del empleado en la lista ordenada alfabéticamente
    // El procedimiento:
    //   1. Crea una subconsulta con ROW_NUMBER() para asignar posiciones a los empleados
    //   2. Filtra por departamento (DEPT_NO = @idDepartamento)
    //   3. Ordena alfabéticamente por APELLIDO
    //   4. Selecciona solo las columnas que mapean al modelo Empleado (sin POSICION)
    //   5. Devuelve el empleado que coincide con la posición solicitada
    //create procedure SP_EMPLEADO_DEPARTAMENTO_POSICION
    //(@idDepartamento int, @posicion int)
    //as
    //    select EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO from 
    //    (select cast(row_number() over (order by APELLIDO) as int) as POSICION,
    //            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    //     from EMP
    //     where DEPT_NO = @idDepartamento) QUERY
    //    where QUERY.POSICION = @posicion
    //go
    #endregion

    /// <summary>
    /// Repositorio para operaciones de datos relacionadas con Hospital (Departamentos y Empleados)
    /// Implementa diferentes técnicas de paginación usando LINQ, Vistas y Stored Procedures
    /// </summary>
    public class RepositoryHospital
    {
        private HospitalContext context;

        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Obtiene el número total de registros en la vista V_DEPARTAMENTOS_INDIVIDUAL
        /// </summary>
        public async Task<int> GetNumeroRegistrosVistaDepartamentosAsync()
        {
            return await context.VistaDepartamentos.CountAsync();
        }

        /// <summary>
        /// Obtiene un departamento específico de la vista según su posición
        /// Usado para navegación registro a registro
        /// </summary>
        public async Task<VistaDepartamento> GetVistaDepartamentoAsync(int posicion)
        {
            VistaDepartamento departamento = await context.VistaDepartamentos.Where(z => z.Posicion == posicion).FirstOrDefaultAsync();

            return departamento;
        }

        /// <summary>
        /// Obtiene un grupo de departamentos desde una posición específica usando LINQ
        /// Devuelve 2 departamentos consecutivos a partir de la posición indicada
        /// </summary>
        public async Task<List<VistaDepartamento>> GetGrupoVistaDepartamentoAsync(int posicion)
        {
            var consulta = from datos in this.context.VistaDepartamentos
                           where datos.Posicion >= posicion && datos.Posicion < posicion + 2
                           select datos;

            return await consulta.ToListAsync();
        }

        /// <summary>
        /// Obtiene un grupo de departamentos usando el Stored Procedure SP_GRUPO_DEPARTAMENTOS
        /// Devuelve 2 departamentos consecutivos a partir de la posición indicada
        /// </summary>
        public async Task<List<Departamento>> GetGrupoDepartamentosAsync(int posicion)
        {
            string sql = "SP_GRUPO_DEPARTAMENTOS @posicion";
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);

            var consulta = this.context.Departamentos.FromSqlRaw(sql, pamPosicion);

            return await consulta.ToListAsync();
        }

        /// <summary>
        /// Obtiene el número total de empleados en la tabla EMP
        /// </summary>
        public async Task<int> GetEmpleadosCountAsync()
        {
            return await this.context.Empleados.CountAsync();
        }

        /// <summary>
        /// Obtiene un grupo de empleados usando el Stored Procedure SP_GRUPO_EMPLEADOS
        /// Devuelve 3 empleados consecutivos a partir de la posición indicada
        /// </summary>
        public async Task<List<Empleado>> GetGrupoEmpleadosAsync(int posicion)
        {
            string sql = "SP_GRUPO_EMPLEADOS @posicion";
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPosicion);

            return await consulta.ToListAsync();
        }

        /// <summary>
        /// Obtiene el número total de empleados con un oficio específico
        /// </summary>
        public async Task<int> GetEmpleadosOficioCountAsync(string oficio)
        {
            return await this.context.Empleados.Where(z => z.Oficio == oficio).CountAsync();
        }

        /// <summary>
        /// Obtiene un grupo de empleados filtrados por oficio usando el Stored Procedure
        /// con parámetro de salida para obtener el número total de registros
        /// Devuelve un modelo que contiene tanto la lista de empleados como el total
        /// </summary>
        public async Task<ModelEmpleadoOficio> GetGrupoEmpleadosOficioAsync(int posicion, string oficio, int registros)
        {
            string sql = "SP_GRUPO_EMPLEADOS_OFICIO @posicion, @oficio";
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);
            SqlParameter pamOficio = new SqlParameter("@oficio", oficio);
            // Parámetro de salida para obtener el número total de registros filtrados
            SqlParameter pamRegistros = new SqlParameter("@registros", 0);
            pamRegistros.Direction = System.Data.ParameterDirection.Output;
            pamRegistros.DbType = System.Data.DbType.Int32;
            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPosicion, pamOficio, pamRegistros);
            List<Empleado> empleados = await consulta.ToListAsync();
            // Obtener el valor del parámetro de salida después de ejecutar la consulta
            registros = (int)pamRegistros.Value;

            return new ModelEmpleadoOficio
            {
                Empleados = empleados,
                NumeroRegistros = registros
            };
        }

        /// <summary>
        /// Obtiene todos los departamentos
        /// Usado para mostrar el listado inicial de departamentos
        /// </summary>
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            return await this.context.Departamentos.ToListAsync();
        }

        /// <summary>
        /// Obtiene un departamento específico por su ID
        /// </summary>
        public async Task<Departamento> GetDepartamentoAsync(int id)
        {
            return await this.context.Departamentos.FirstOrDefaultAsync(d => d.IdDepartamento == id);
        }

        /// <summary>
        /// Obtiene el número total de empleados de un departamento específico
        /// Usado para calcular la paginación y navegación
        /// </summary>
        public async Task<int> GetEmpleadosDepartamentoCountAsync(int idDepartamento)
        {
            return await this.context.Empleados.Where(e => e.IdDepartamento == idDepartamento).CountAsync();
        }

        /// <summary>
        /// Obtiene un empleado específico de un departamento según su posición
        /// Usa el Stored Procedure SP_EMPLEADO_DEPARTAMENTO_POSICION
        /// Permite navegación registro a registro dentro de un departamento
        /// Los empleados están ordenados alfabéticamente por apellido
        /// </summary>
        /// <param name="idDepartamento">ID del departamento</param>
        /// <param name="posicion">Posición del empleado (1-based index)</param>
        /// <returns>El empleado en la posición especificada o null si no existe</returns>
        public async Task<Empleado> GetEmpleadoDepartamentoByPosicionAsync(int idDepartamento, int posicion)
        {
            // Validar que los parámetros sean válidos
            if (idDepartamento <= 0 || posicion <= 0)
            {
                return null;
            }

            // Ejecutar el stored procedure con EXEC para evitar problemas de composición
            string sql = "EXEC SP_EMPLEADO_DEPARTAMENTO_POSICION @idDepartamento, @posicion";
            SqlParameter pamIdDepartamento = new SqlParameter("@idDepartamento", idDepartamento);
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);

            // Ejecutar la consulta y obtener la lista completa antes de filtrar
            // ToListAsync() materializa los resultados del SP
            var empleados = await this.context.Empleados
                .FromSqlRaw(sql, pamIdDepartamento, pamPosicion)
                .ToListAsync();

            // Devolver el primer empleado (el SP solo devuelve uno)
            return empleados.FirstOrDefault();
        }
    }
}

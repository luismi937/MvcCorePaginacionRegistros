using Microsoft.AspNetCore.Mvc;
using MvcCorePaginacionRegistros.Models;
using MvcCorePaginacionRegistros.Repositories;

namespace MvcCorePaginacionRegistros.Controllers
{
    /// <summary>
    /// Controlador que maneja diferentes tipos de paginación para Departamentos y Empleados
    /// Implementa: paginación registro a registro, paginación por grupos, y filtrado por oficio
    /// </summary>
    public class PaginacionController : Controller
    {
        private RepositoryHospital repo;

        public PaginacionController(RepositoryHospital repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region PAGINACIÓN REGISTRO A REGISTRO - VISTA DEPARTAMENTOS

        /// <summary>
        /// Muestra un departamento individual con navegación registro a registro
        /// Permite moverse al siguiente, anterior, primero y último registro
        /// </summary>
        /// <param name="posicion">Posición del registro actual (1-based)</param>
        public async Task<IActionResult> RegistroVistaDepartamento(int? posicion)
        {
            // Si no se proporciona posición, empezar desde el primer registro
            if (posicion == null)
            {
                posicion = 1;
            }

            // Obtener el número total de registros para calcular navegación
            int numeroRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();

            // Calcular posición siguiente (no puede exceder el último registro)
            int siguiente = posicion.Value + 1;
            if (siguiente > numeroRegistros)
            {
                siguiente = numeroRegistros;
            }

            // Calcular posición anterior (no puede ser menor que 1)
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            // Pasar datos de navegación a la vista
            ViewData["ULTIMO"] = numeroRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;

            // Obtener el departamento de la posición actual
            VistaDepartamento vistaDepartamento = await this.repo.GetVistaDepartamentoAsync(posicion.Value);

            return View(vistaDepartamento);
        }

        #endregion

        #region PAGINACIÓN POR GRUPOS - VISTA DEPARTAMENTOS

        /// <summary>
        /// Muestra un grupo de departamentos (2 por página) desde la vista
        /// Usa LINQ para filtrar los registros
        /// </summary>
        public async Task<IActionResult> GrupoVistaDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();

            ViewData["NUMEROREGISTROS"] = numeroRegistros;
            ViewData["POSICIONACTUAL"] = posicion.Value;

            List<VistaDepartamento> departamentos = await this.repo.GetGrupoVistaDepartamentoAsync(posicion.Value);

            return View(departamentos);
        }

        #endregion

        #region PAGINACIÓN POR GRUPOS - STORED PROCEDURE DEPARTAMENTOS

        /// <summary>
        /// Muestra un grupo de departamentos (2 por página) usando Stored Procedure
        /// </summary>
        public async Task<IActionResult> GrupoDepartamentos(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numeroRegistros = await this.repo.GetNumeroRegistrosVistaDepartamentosAsync();

            ViewData["NUMEROREGISTROS"] = numeroRegistros;
            ViewData["POSICIONACTUAL"] = posicion.Value;

            List<Departamento> departamentos = await this.repo.GetGrupoDepartamentosAsync(posicion.Value);

            return View(departamentos);
        }

        #endregion

        #region PAGINACIÓN POR GRUPOS - EMPLEADOS

        /// <summary>
        /// Muestra un grupo de empleados (3 por página) usando Stored Procedure
        /// </summary>
        public async Task<IActionResult> PaginarGrupoEmpleados(int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            // Obtener el total de empleados para generar los enlaces de paginación
            int numRegistros = await this.repo.GetEmpleadosCountAsync();

            ViewData["REGISTROS"] = numRegistros;

            // Obtener el grupo de empleados para la posición actual
            List<Empleado> empleados = await this.repo.GetGrupoEmpleadosAsync(posicion.Value);

            return View(empleados);
        }

        #endregion

        #region PAGINACIÓN POR OFICIO - EMPLEADOS

        /// <summary>
        /// Muestra empleados filtrados por oficio con paginación (3 por página)
        /// Método GET: Muestra el formulario inicial o los resultados si hay parámetros
        /// </summary>
        public async Task<IActionResult> EmpleadosOficio(int? posicion, string oficio)
        {
            // Si no hay posición ni oficio, mostrar solo el formulario de búsqueda
            if (posicion == null)
            {
                posicion = 1;
                return View();
            }
            else
            {
                // Obtener el número de empleados con este oficio
                int numRegistros = await this.repo.GetEmpleadosOficioCountAsync(oficio);
                // Obtener el modelo con empleados y total de registros
                ModelEmpleadoOficio model = await this.repo.GetGrupoEmpleadosOficioAsync(posicion.Value, oficio, numRegistros);
                ViewData["REGISTROS"] = model.NumeroRegistros;
                ViewData["OFICIO"] = oficio;
                return View(model);
            }
        }

        /// <summary>
        /// Procesa el formulario de búsqueda por oficio
        /// Método POST: Recibe el oficio desde el formulario
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> EmpleadosOficio(string oficio, int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            
            int numRegistros = await this.repo.GetEmpleadosOficioCountAsync(oficio);
            ViewData["REGISTROS"] = numRegistros;
            ViewData["OFICIO"] = oficio;
            ModelEmpleadoOficio model = await this.repo.GetGrupoEmpleadosOficioAsync(posicion.Value, oficio, numRegistros);
            return View(model.Empleados);
        }

        #endregion

        #region DEPARTAMENTOS CON EMPLEADOS - NAVEGACIÓN REGISTRO A REGISTRO

        /// <summary>
        /// Muestra un departamento con sus empleados paginados registro a registro
        /// Permite seleccionar un departamento del menú y navegar entre sus empleados
        /// Navegación: Primero, Anterior, Siguiente, Último
        /// </summary>
        /// <param name="id">ID del departamento a mostrar</param>
        /// <param name="posicion">Posición del empleado actual dentro del departamento</param>
        public async Task<IActionResult> DepartamentoEmpleados(int? id, int? posicion)
        {
            // Si no se proporciona ID, redirigir al Index
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            // Si no se proporciona posición, empezar desde el primer empleado
            if (posicion == null || posicion < 1)
            {
                posicion = 1;
            }

            // Obtener los datos del departamento seleccionado
            Departamento departamento = await this.repo.GetDepartamentoAsync(id.Value);
            
            // Validar que el departamento existe
            if (departamento == null)
            {
                return NotFound("Departamento no encontrado");
            }

            // Obtener el número total de empleados en este departamento
            int numeroEmpleados = await this.repo.GetEmpleadosDepartamentoCountAsync(id.Value);

            // Caso especial: departamento sin empleados
            if (numeroEmpleados == 0)
            {
                ViewData["DEPARTAMENTO"] = departamento;
                ViewData["IDDEPARTAMENTO"] = id.Value;
                ViewData["POSICIONACTUAL"] = 0;
                ViewData["PRIMERO"] = 0;
                ViewData["ULTIMO"] = 0;
                ViewData["SIGUIENTE"] = 0;
                ViewData["ANTERIOR"] = 0;
                return View((Empleado)null);
            }

            // Ajustar la posición si excede el número de empleados
            if (posicion > numeroEmpleados)
            {
                posicion = numeroEmpleados;
            }

            // Obtener el empleado en la posición actual usando el Stored Procedure
            Empleado empleado = await this.repo.GetEmpleadoDepartamentoByPosicionAsync(id.Value, posicion.Value);

            // Calcular posición siguiente
            int siguiente = posicion.Value + 1;
            if (siguiente > numeroEmpleados)
            {
                siguiente = numeroEmpleados;
            }

            // Calcular posición anterior
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            // Pasar todos los datos necesarios a la vista
            ViewData["DEPARTAMENTO"] = departamento;
            ViewData["IDDEPARTAMENTO"] = id.Value;
            ViewData["POSICIONACTUAL"] = posicion.Value;
            ViewData["PRIMERO"] = 1;
            ViewData["ULTIMO"] = numeroEmpleados;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;

            return View(empleado);
        }

        #endregion
    }
}
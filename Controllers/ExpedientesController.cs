using GestionExpedientes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;

namespace GestionExpedientes.Controllers
{
    // Controlador para manejar todo lo relacionado con expedientes
    public class ExpedientesController : Controller
    {
        // Aqui guardamos todos los expedientes en una lista
        private static List<Expediente> listaDeExpedientes = new List<Expediente>();

        // Variable para ir contando los IDs
        private static int siguienteId = 1;

        // Esta funcion obtiene la lista de alumnos desde el otro controlador
        private List<Alumno> ObtenerListaDeAlumnos()
        {
            List<Alumno> alumnos = AlumnosController.ObtenerTodos();
            return alumnos;
        }

        // Esta funcion obtiene la lista de materias desde el otro controlador
        private List<Materia> ObtenerListaDeMaterias()
        {
            List<Materia> materias = MateriasController.ObtenerTodas();
            return materias;
        }

        // Esta funcion muestra todos los expedientes
        public IActionResult Index()
        {
            // Obtenemos las listas de alumnos y materias
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();
            List<Materia> todasLasMaterias = ObtenerListaDeMaterias();

            // Recorremos todos los expedientes para ponerles los nombres
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                Expediente expedienteActual = listaDeExpedientes[i];

                // Buscamos el alumno que corresponde a este expediente
                Alumno alumnoDelExpediente = null;
                int j = 0;
                while (j < todosLosAlumnos.Count)
                {
                    if (todosLosAlumnos[j].AlumnoId == expedienteActual.AlumnoId)
                    {
                        alumnoDelExpediente = todosLosAlumnos[j];
                        break;
                    }
                    j = j + 1;
                }

                // Buscamos la materia que corresponde a este expediente
                Materia materiaDelExpediente = null;
                int k = 0;
                while (k < todasLasMaterias.Count)
                {
                    if (todasLasMaterias[k].MateriaId == expedienteActual.MateriaId)
                    {
                        materiaDelExpediente = todasLasMaterias[k];
                        break;
                    }
                    k = k + 1;
                }

                // Le ponemos el nombre del alumno al expediente
                if (alumnoDelExpediente != null)
                {
                    string nombreCompleto = alumnoDelExpediente.Nombre + " " + alumnoDelExpediente.Apellido;
                    expedienteActual.NombreAlumno = nombreCompleto;
                }
                else
                {
                    expedienteActual.NombreAlumno = "Desconocido";
                }

                // Le ponemos el nombre de la materia al expediente
                if (materiaDelExpediente != null)
                {
                    expedienteActual.NombreMateria = materiaDelExpediente.NombreMateria;
                }
                else
                {
                    expedienteActual.NombreMateria = "Desconocida";
                }

                i = i + 1;
            }

            // Mostramos la vista con todos los expedientes
            return View(listaDeExpedientes);
        }

        // Esta funcion muestra los detalles de un expediente especifico
        public IActionResult Details(int id)
        {
            // Variable para guardar el expediente que encontremos
            Expediente expedienteEncontrado = null;

            // Buscamos el expediente en la lista
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                if (listaDeExpedientes[i].ExpedienteId == id)
                {
                    expedienteEncontrado = listaDeExpedientes[i];
                    break;
                }
                i = i + 1;
            }

            // Si no encontramos el expediente, mostramos error
            if (expedienteEncontrado == null)
            {
                return NotFound();
            }

            // Buscamos los nombres del alumno y la materia
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();
            List<Materia> todasLasMaterias = ObtenerListaDeMaterias();

            // Buscamos el alumno
            Alumno alumnoDelExpediente = null;
            int j = 0;
            while (j < todosLosAlumnos.Count)
            {
                if (todosLosAlumnos[j].AlumnoId == expedienteEncontrado.AlumnoId)
                {
                    alumnoDelExpediente = todosLosAlumnos[j];
                    break;
                }
                j = j + 1;
            }

            // Buscamos la materia
            Materia materiaDelExpediente = null;
            int k = 0;
            while (k < todasLasMaterias.Count)
            {
                if (todasLasMaterias[k].MateriaId == expedienteEncontrado.MateriaId)
                {
                    materiaDelExpediente = todasLasMaterias[k];
                    break;
                }
                k = k + 1;
            }

            // Le ponemos los nombres
            if (alumnoDelExpediente != null)
            {
                string nombreCompleto = alumnoDelExpediente.Nombre + " " + alumnoDelExpediente.Apellido;
                expedienteEncontrado.NombreAlumno = nombreCompleto;
            }

            if (materiaDelExpediente != null)
            {
                expedienteEncontrado.NombreMateria = materiaDelExpediente.NombreMateria;
            }

            // Mostramos los detalles
            return View(expedienteEncontrado);
        }
        // Esta funcion muestra el formulario para crear un expediente nuevo
        public IActionResult Create()
        {
            // Obtenemos las listas de alumnos y materias
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();
            List<Materia> todasLasMaterias = ObtenerListaDeMaterias();

            // Preparamos las listas para los dropdowns
            ViewBag.Alumnos = new SelectList(todosLosAlumnos, "AlumnoId", "Nombre");
            ViewBag.Materias = new SelectList(todasLasMaterias, "MateriaId", "NombreMateria");

            return View();
        }

        // Esta funcion guarda el expediente nuevo en la lista
        [HttpPost]
        public IActionResult Create(Expediente nuevoExpediente)
        {
            // Le asignamos un ID al nuevo expediente
            nuevoExpediente.ExpedienteId = siguienteId;

            // Aumentamos el contador para el proximo expediente
            siguienteId = siguienteId + 1;

            // Agregamos el expediente a la lista
            listaDeExpedientes.Add(nuevoExpediente);

            // Volvemos a la lista de expedientes
            return RedirectToAction("Index");
        }

        // Esta funcion muestra el formulario para editar un expediente
        public IActionResult Edit(int id)
        {
            // Variable para guardar el expediente que vamos a editar
            Expediente expedienteParaEditar = null;

            // Buscamos el expediente en la lista
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                if (listaDeExpedientes[i].ExpedienteId == id)
                {
                    expedienteParaEditar = listaDeExpedientes[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (expedienteParaEditar == null)
            {
                return NotFound();
            }

            // Obtenemos las listas de alumnos y materias
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();
            List<Materia> todasLasMaterias = ObtenerListaDeMaterias();

            // Preparamos las listas para los dropdowns (con el valor actual seleccionado)
            ViewBag.Alumnos = new SelectList(todosLosAlumnos, "AlumnoId", "Nombre", expedienteParaEditar.AlumnoId);
            ViewBag.Materias = new SelectList(todasLasMaterias, "MateriaId", "NombreMateria", expedienteParaEditar.MateriaId);

            return View(expedienteParaEditar);
        }

        // Esta funcion guarda los cambios del expediente editado
        [HttpPost]
        public IActionResult Edit(int id, Expediente expedienteConCambios)
        {
            // Variable para guardar el expediente original
            Expediente expedienteOriginal = null;

            // Buscamos el expediente en la lista
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                if (listaDeExpedientes[i].ExpedienteId == id)
                {
                    expedienteOriginal = listaDeExpedientes[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (expedienteOriginal == null)
            {
                return NotFound();
            }

            // Actualizamos los datos uno por uno
            expedienteOriginal.AlumnoId = expedienteConCambios.AlumnoId;
            expedienteOriginal.MateriaId = expedienteConCambios.MateriaId;
            expedienteOriginal.NotaFinal = expedienteConCambios.NotaFinal;
            expedienteOriginal.Observaciones = expedienteConCambios.Observaciones;

            // Volvemos a la lista de expedientes
            return RedirectToAction("Index");
        }

        // Esta funcion muestra la confirmacion antes de eliminar
        public IActionResult Delete(int id)
        {
            // Variable para guardar el expediente que vamos a eliminar
            Expediente expedienteParaEliminar = null;

            // Buscamos el expediente en la lista
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                if (listaDeExpedientes[i].ExpedienteId == id)
                {
                    expedienteParaEliminar = listaDeExpedientes[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (expedienteParaEliminar == null)
            {
                return NotFound();
            }

            // Buscamos los nombres del alumno y la materia
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();
            List<Materia> todasLasMaterias = ObtenerListaDeMaterias();

            // Buscamos el alumno
            Alumno alumnoDelExpediente = null;
            int j = 0;
            while (j < todosLosAlumnos.Count)
            {
                if (todosLosAlumnos[j].AlumnoId == expedienteParaEliminar.AlumnoId)
                {
                    alumnoDelExpediente = todosLosAlumnos[j];
                    break;
                }
                j = j + 1;
            }

            // Buscamos la materia
            Materia materiaDelExpediente = null;
            int k = 0;
            while (k < todasLasMaterias.Count)
            {
                if (todasLasMaterias[k].MateriaId == expedienteParaEliminar.MateriaId)
                {
                    materiaDelExpediente = todasLasMaterias[k];
                    break;
                }
                k = k + 1;
            }

            // Le ponemos los nombres
            if (alumnoDelExpediente != null)
            {
                string nombreCompleto = alumnoDelExpediente.Nombre + " " + alumnoDelExpediente.Apellido;
                expedienteParaEliminar.NombreAlumno = nombreCompleto;
            }

            if (materiaDelExpediente != null)
            {
                expedienteParaEliminar.NombreMateria = materiaDelExpediente.NombreMateria;
            }

            return View(expedienteParaEliminar);
        }

        // Esta funcion realmente elimina el expediente de la lista
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Variable para guardar el expediente que vamos a eliminar
            Expediente expedienteParaEliminar = null;

            // Buscamos el expediente en la lista
            int i = 0;
            while (i < listaDeExpedientes.Count)
            {
                if (listaDeExpedientes[i].ExpedienteId == id)
                {
                    expedienteParaEliminar = listaDeExpedientes[i];
                    break;
                }
                i = i + 1;
            }

            // Si lo encontramos, lo eliminamos
            if (expedienteParaEliminar != null)
            {
                listaDeExpedientes.Remove(expedienteParaEliminar);
            }

            // Volvemos a la lista de expedientes
            return RedirectToAction("Index");
        }

        // Esta funcion muestra los promedios de todos los alumnos
        public IActionResult PromediosPorAlumno()
        {
            // Obtenemos la lista de alumnos
            List<Alumno> todosLosAlumnos = ObtenerListaDeAlumnos();

            // Lista donde vamos a guardar los promedios
            List<PromedioAlumno> listaDePromedios = new List<PromedioAlumno>();

            // Calculamos el promedio para cada alumno
            int i = 0;
            while (i < todosLosAlumnos.Count)
            {
                Alumno alumnoActual = todosLosAlumnos[i];

                // Buscamos todos los expedientes de este alumno
                List<Expediente> expedientesDelAlumno = new List<Expediente>();
                int j = 0;
                while (j < listaDeExpedientes.Count)
                {
                    if (listaDeExpedientes[j].AlumnoId == alumnoActual.AlumnoId)
                    {
                        expedientesDelAlumno.Add(listaDeExpedientes[j]);
                    }
                    j = j + 1;
                }

                // Si el alumno tiene expedientes, calculamos su promedio
                if (expedientesDelAlumno.Count > 0)
                {
                    // Sumamos todas las notas
                    decimal sumaDeNotas = 0;
                    int k = 0;
                    while (k < expedientesDelAlumno.Count)
                    {
                        sumaDeNotas = sumaDeNotas + expedientesDelAlumno[k].NotaFinal;
                        k = k + 1;
                    }

                    // Calculamos el promedio
                    decimal promedio = sumaDeNotas / expedientesDelAlumno.Count;

                    // Creamos el objeto para mostrar el promedio
                    PromedioAlumno promedioDelAlumno = new PromedioAlumno();
                    promedioDelAlumno.NombreCompleto = alumnoActual.Nombre + " " + alumnoActual.Apellido;
                    promedioDelAlumno.Grado = alumnoActual.Grado;
                    promedioDelAlumno.Promedio = promedio;

                    // Lo agregamos a la lista
                    listaDePromedios.Add(promedioDelAlumno);
                }

                i = i + 1;
            }

            // Mostramos la vista con los promedios
            return View(listaDePromedios);
        }

        // Esta funcion permite agregar expedientes desde otros lados
        public static void AgregarExpediente(Expediente expediente)
        {
            listaDeExpedientes.Add(expediente);

            // Actualizamos el contador si es necesario
            if (expediente.ExpedienteId >= siguienteId)
            {
                siguienteId = expediente.ExpedienteId + 1;
            }
        }
    }

    // Clase auxiliar para mostrar los promedios
    public class PromedioAlumno
    {
        public string NombreCompleto { get; set; } = "";
        public string Grado { get; set; } = "";
        public decimal Promedio { get; set; }
    }
}

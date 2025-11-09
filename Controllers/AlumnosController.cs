using Microsoft.AspNetCore.Mvc;
using GestionExpedientes.Models;

namespace GestionExpedientes.Controllers
{
    // Controlador para manejar todo lo relacionado con alumnos
    public class AlumnosController : Controller
    {
        // Aqui guardamos todos los alumnos en una lista
        private static List<Alumno> listaDeAlumnos = new List<Alumno>();

        // Variable para ir contando los IDs
        private static int siguienteId = 1;

        // Esta funcion muestra todos los alumnos
        public IActionResult Index()
        {
            // Le pasamos la lista de alumnos a la vista
            return View(listaDeAlumnos);
        }

        // Esta funcion muestra los detalles de un alumno especifico
        public IActionResult Details(int id)
        {
            // Variable para guardar el alumno que encontremos
            Alumno alumnoEncontrado = null;

            // Buscamos el alumno en la lista
            int i = 0;
            while (i < listaDeAlumnos.Count)
            {
                if (listaDeAlumnos[i].AlumnoId == id)
                {
                    alumnoEncontrado = listaDeAlumnos[i];
                    break;
                }
                i = i + 1;
            }

            // Si no encontramos el alumno, mostramos error
            if (alumnoEncontrado == null)
            {
                return NotFound();
            }

            // Si lo encontramos, mostramos sus detalles
            return View(alumnoEncontrado);
        }

        // Esta funcion muestra el formulario para crear un alumno nuevo
        public IActionResult Create()
        {
            return View();
        }

        // Esta funcion guarda el alumno nuevo en la lista
        [HttpPost]
        public IActionResult Create(Alumno nuevoAlumno)
        {
            // Le asignamos un ID al nuevo alumno
            nuevoAlumno.AlumnoId = siguienteId;

            // Aumentamos el contador para el proximo alumno
            siguienteId = siguienteId + 1;

            // Agregamos el alumno a la lista
            listaDeAlumnos.Add(nuevoAlumno);

            // Volvemos a la lista de alumnos
            return RedirectToAction("Index");
        }

        // Esta funcion muestra el formulario para editar un alumno
        public IActionResult Edit(int id)
        {
            // Variable para guardar el alumno que vamos a editar
            Alumno alumnoParaEditar = null;

            // Buscamos el alumno en la lista
            int i = 0;
            while (i < listaDeAlumnos.Count)
            {
                if (listaDeAlumnos[i].AlumnoId == id)
                {
                    alumnoParaEditar = listaDeAlumnos[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (alumnoParaEditar == null)
            {
                return NotFound();
            }

            // Si lo encontramos, mostramos el formulario de edicion
            return View(alumnoParaEditar);
        }

        // Esta funcion guarda los cambios del alumno editado
        [HttpPost]
        public IActionResult Edit(int id, Alumno alumnoConCambios)
        {
            // Variable para guardar el alumno original
            Alumno alumnoOriginal = null;

            // Buscamos el alumno en la lista
            int i = 0;
            while (i < listaDeAlumnos.Count)
            {
                if (listaDeAlumnos[i].AlumnoId == id)
                {
                    alumnoOriginal = listaDeAlumnos[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (alumnoOriginal == null)
            {
                return NotFound();
            }

            // Actualizamos los datos uno por uno
            alumnoOriginal.Nombre = alumnoConCambios.Nombre;
            alumnoOriginal.Apellido = alumnoConCambios.Apellido;
            alumnoOriginal.FechaNacimiento = alumnoConCambios.FechaNacimiento;
            alumnoOriginal.Grado = alumnoConCambios.Grado;

            // Volvemos a la lista de alumnos
            return RedirectToAction("Index");
        }

        // Esta funcion muestra la confirmacion antes de eliminar
        public IActionResult Delete(int id)
        {
            // Variable para guardar el alumno que vamos a eliminar
            Alumno alumnoParaEliminar = null;

            // Buscamos el alumno en la lista
            int i = 0;
            while (i < listaDeAlumnos.Count)
            {
                if (listaDeAlumnos[i].AlumnoId == id)
                {
                    alumnoParaEliminar = listaDeAlumnos[i];
                    break;
                }
                i = i + 1;
            }

            // Si no lo encontramos, mostramos error
            if (alumnoParaEliminar == null)
            {
                return NotFound();
            }

            // Si lo encontramos, mostramos la confirmacion
            return View(alumnoParaEliminar);
        }

        // Esta funcion realmente elimina el alumno de la lista
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Variable para guardar el alumno que vamos a eliminar
            Alumno alumnoParaEliminar = null;

            // Buscamos el alumno en la lista
            int i = 0;
            while (i < listaDeAlumnos.Count)
            {
                if (listaDeAlumnos[i].AlumnoId == id)
                {
                    alumnoParaEliminar = listaDeAlumnos[i];
                    break;
                }
                i = i + 1;
            }

            // Si lo encontramos, lo eliminamos
            if (alumnoParaEliminar != null)
            {
                listaDeAlumnos.Remove(alumnoParaEliminar);
            }

            // Volvemos a la lista de alumnos
            return RedirectToAction("Index");
        }

        // Esta funcion permite que otros controladores vean los alumnos
        public static List<Alumno> ObtenerTodos()
        {
            return listaDeAlumnos;
        }

        // Esta funcion permite agregar alumnos desde otros lados
        public static void AgregarAlumno(Alumno alumno)
        {
            listaDeAlumnos.Add(alumno);

            // Actualizamos el contador si es necesario
            if (alumno.AlumnoId >= siguienteId)
            {
                siguienteId = alumno.AlumnoId + 1;
            }
        }
    }
}
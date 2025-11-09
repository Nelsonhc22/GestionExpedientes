using Microsoft.AspNetCore.Mvc;
using GestionExpedientes.Models;

namespace GestionExpedientes.Controllers
{
    // Controlador para manejar todo lo relacionado con materias
    public class MateriasController : Controller
    {
        // Aqui guardamos todas las materias en una lista
        private static List<Materia> listaDeMaterias = new List<Materia>();

        // Variable para ir contando los IDs
        private static int siguienteId = 1;

        // Esta funcion muestra todas las materias
        public IActionResult Index()
        {
            // Le pasamos la lista de materias a la vista
            return View(listaDeMaterias);
        }

        // Esta funcion muestra los detalles de una materia especifica
        public IActionResult Details(int id)
        {
            // Variable para guardar la materia que encontremos
            Materia materiaEncontrada = null;

            // Buscamos la materia en la lista
            int i = 0;
            while (i < listaDeMaterias.Count)
            {
                if (listaDeMaterias[i].MateriaId == id)
                {
                    materiaEncontrada = listaDeMaterias[i];
                    break;
                }
                i = i + 1;
            }

            // Si no encontramos la materia, mostramos error
            if (materiaEncontrada == null)
            {
                return NotFound();
            }

            // Si la encontramos, mostramos sus detalles
            return View(materiaEncontrada);
        }

        // Esta funcion muestra el formulario para crear una materia nueva
        public IActionResult Create()
        {
            return View();
        }

        // Esta funcion guarda la materia nueva en la lista
        [HttpPost]
        public IActionResult Create(Materia nuevaMateria)
        {
            // Le asignamos un ID a la nueva materia
            nuevaMateria.MateriaId = siguienteId;

            // Aumentamos el contador para la proxima materia
            siguienteId = siguienteId + 1;

            // Agregamos la materia a la lista
            listaDeMaterias.Add(nuevaMateria);

            // Volvemos a la lista de materias
            return RedirectToAction("Index");
        }

        // Esta funcion muestra el formulario para editar una materia
        public IActionResult Edit(int id)
        {
            // Variable para guardar la materia que vamos a editar
            Materia materiaParaEditar = null;

            // Buscamos la materia en la lista
            int i = 0;
            while (i < listaDeMaterias.Count)
            {
                if (listaDeMaterias[i].MateriaId == id)
                {
                    materiaParaEditar = listaDeMaterias[i];
                    break;
                }
                i = i + 1;
            }

            // Si no la encontramos, mostramos error
            if (materiaParaEditar == null)
            {
                return NotFound();
            }

            // Si la encontramos, mostramos el formulario de edicion
            return View(materiaParaEditar);
        }

        // Esta funcion guarda los cambios de la materia editada
        [HttpPost]
        public IActionResult Edit(int id, Materia materiaConCambios)
        {
            // Variable para guardar la materia original
            Materia materiaOriginal = null;

            // Buscamos la materia en la lista
            int i = 0;
            while (i < listaDeMaterias.Count)
            {
                if (listaDeMaterias[i].MateriaId == id)
                {
                    materiaOriginal = listaDeMaterias[i];
                    break;
                }
                i = i + 1;
            }

            // Si no la encontramos, mostramos error
            if (materiaOriginal == null)
            {
                return NotFound();
            }

            // Actualizamos los datos uno por uno
            materiaOriginal.NombreMateria = materiaConCambios.NombreMateria;
            materiaOriginal.Docente = materiaConCambios.Docente;

            // Volvemos a la lista de materias
            return RedirectToAction("Index");
        }

        // Esta funcion muestra la confirmacion antes de eliminar
        public IActionResult Delete(int id)
        {
            // Variable para guardar la materia que vamos a eliminar
            Materia materiaParaEliminar = null;

            // Buscamos la materia en la lista
            int i = 0;
            while (i < listaDeMaterias.Count)
            {
                if (listaDeMaterias[i].MateriaId == id)
                {
                    materiaParaEliminar = listaDeMaterias[i];
                    break;
                }
                i = i + 1;
            }

            // Si no la encontramos, mostramos error
            if (materiaParaEliminar == null)
            {
                return NotFound();
            }

            // Si la encontramos, mostramos la confirmacion
            return View(materiaParaEliminar);
        }

        // Esta funcion realmente elimina la materia de la lista
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Variable para guardar la materia que vamos a eliminar
            Materia materiaParaEliminar = null;

            // Buscamos la materia en la lista
            int i = 0;
            while (i < listaDeMaterias.Count)
            {
                if (listaDeMaterias[i].MateriaId == id)
                {
                    materiaParaEliminar = listaDeMaterias[i];
                    break;
                }
                i = i + 1;
            }

            // Si la encontramos, la eliminamos
            if (materiaParaEliminar != null)
            {
                listaDeMaterias.Remove(materiaParaEliminar);
            }

            // Volvemos a la lista de materias
            return RedirectToAction("Index");
        }

        // Esta funcion permite que otros controladores vean las materias
        public static List<Materia> ObtenerTodas()
        {
            return listaDeMaterias;
        }

        // Esta funcion permite agregar materias desde otros lados
        public static void AgregarMateria(Materia materia)
        {
            listaDeMaterias.Add(materia);

            // Actualizamos el contador si es necesario
            if (materia.MateriaId >= siguienteId)
            {
                siguienteId = materia.MateriaId + 1;
            }
        }
    }
}
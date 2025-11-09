using GestionExpedientes.Controllers;
using GestionExpedientes.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// constructor de la aplicacion
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Configuracion de la aplicacion
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Configuracion de las rutas (URLs) de la aplicacion
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

CargarDatosDePrueba();

app.Run();

// Esta funcion carga algunos datos de ejemplo para probar la app
void CargarDatosDePrueba()
{
    List<Alumno> alumnosActuales = AlumnosController.ObtenerTodos();

    // datos de ejemplo de alumnos
    if (alumnosActuales.Count == 0)
    {
        Alumno alumno1 = new Alumno();
        alumno1.AlumnoId = 1;
        alumno1.Nombre = "Juan";
        alumno1.Apellido = "Pérez";
        alumno1.FechaNacimiento = new DateTime(2005, 5, 15);
        alumno1.Grado = "10mo";
        AlumnosController.AgregarAlumno(alumno1);

        Alumno alumno2 = new Alumno();
        alumno2.AlumnoId = 2;
        alumno2.Nombre = "María";
        alumno2.Apellido = "González";
        alumno2.FechaNacimiento = new DateTime(2006, 3, 22);
        alumno2.Grado = "9no";
        AlumnosController.AgregarAlumno(alumno2);

        Alumno alumno3 = new Alumno();
        alumno3.AlumnoId = 3;
        alumno3.Nombre = "Carlos";
        alumno3.Apellido = "Rodríguez";
        alumno3.FechaNacimiento = new DateTime(2005, 8, 10);
        alumno3.Grado = "10mo";
        AlumnosController.AgregarAlumno(alumno3);

        Alumno alumno4 = new Alumno();
        alumno4.AlumnoId = 4;
        alumno4.Nombre = "Ana";
        alumno4.Apellido = "Martínez";
        alumno4.FechaNacimiento = new DateTime(2006, 1, 30);
        alumno4.Grado = "9no";
        AlumnosController.AgregarAlumno(alumno4);

        Materia materia1 = new Materia();
        materia1.MateriaId = 1;
        materia1.NombreMateria = "Matemáticas";
        materia1.Docente = "Prof. García";
        MateriasController.AgregarMateria(materia1);

        Materia materia2 = new Materia();
        materia2.MateriaId = 2;
        materia2.NombreMateria = "Lenguaje";
        materia2.Docente = "Prof. Hernández";
        MateriasController.AgregarMateria(materia2);

        Materia materia3 = new Materia();
        materia3.MateriaId = 3;
        materia3.NombreMateria = "Ciencias Naturales";
        materia3.Docente = "Prof. López";
        MateriasController.AgregarMateria(materia3);

        Materia materia4 = new Materia();
        materia4.MateriaId = 4;
        materia4.NombreMateria = "Historia";
        materia4.Docente = "Prof. Ramírez";
        MateriasController.AgregarMateria(materia4);

        Expediente exp1 = new Expediente();
        exp1.ExpedienteId = 1;
        exp1.AlumnoId = 1;
        exp1.MateriaId = 1;
        exp1.NotaFinal = 8.5m;
        exp1.Observaciones = "Buen desempeño";
        ExpedientesController.AgregarExpediente(exp1);

        Expediente exp2 = new Expediente();
        exp2.ExpedienteId = 2;
        exp2.AlumnoId = 1;
        exp2.MateriaId = 2;
        exp2.NotaFinal = 9.0m;
        exp2.Observaciones = "Excelente participación";
        ExpedientesController.AgregarExpediente(exp2);

        Expediente exp3 = new Expediente();
        exp3.ExpedienteId = 3;
        exp3.AlumnoId = 1;
        exp3.MateriaId = 3;
        exp3.NotaFinal = 7.5m;
        exp3.Observaciones = "Debe mejorar";
        ExpedientesController.AgregarExpediente(exp3);

        Expediente exp4 = new Expediente();
        exp4.ExpedienteId = 4;
        exp4.AlumnoId = 2;
        exp4.MateriaId = 1;
        exp4.NotaFinal = 9.5m;
        exp4.Observaciones = "Sobresaliente";
        ExpedientesController.AgregarExpediente(exp4);

        Expediente exp5 = new Expediente();
        exp5.ExpedienteId = 5;
        exp5.AlumnoId = 2;
        exp5.MateriaId = 2;
        exp5.NotaFinal = 8.0m;
        exp5.Observaciones = "Muy bien";
        ExpedientesController.AgregarExpediente(exp5);

        Expediente exp6 = new Expediente();
        exp6.ExpedienteId = 6;
        exp6.AlumnoId = 2;
        exp6.MateriaId = 4;
        exp6.NotaFinal = 8.8m;
        exp6.Observaciones = "Buen análisis";
        ExpedientesController.AgregarExpediente(exp6);

        Expediente exp7 = new Expediente();
        exp7.ExpedienteId = 7;
        exp7.AlumnoId = 3;
        exp7.MateriaId = 1;
        exp7.NotaFinal = 7.0m;
        exp7.Observaciones = "Regular";
        ExpedientesController.AgregarExpediente(exp7);

        Expediente exp8 = new Expediente();
        exp8.ExpedienteId = 8;
        exp8.AlumnoId = 3;
        exp8.MateriaId = 3;
        exp8.NotaFinal = 8.2m;
        exp8.Observaciones = "Buen trabajo";
        ExpedientesController.AgregarExpediente(exp8);

        Expediente exp9 = new Expediente();
        exp9.ExpedienteId = 9;
        exp9.AlumnoId = 4;
        exp9.MateriaId = 2;
        exp9.NotaFinal = 9.2m;
        exp9.Observaciones = "Excelente redacción";
        ExpedientesController.AgregarExpediente(exp9);

        Expediente exp10 = new Expediente();
        exp10.ExpedienteId = 10;
        exp10.AlumnoId = 4;
        exp10.MateriaId = 4;
        exp10.NotaFinal = 8.7m;
        exp10.Observaciones = "Muy buena comprensión";
        ExpedientesController.AgregarExpediente(exp10);
    }
}
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var registroFacade = new RegistroConsultaFacade();
var recepcion = new Recepcion(registroFacade);
var emergencias = new Emergencias(registroFacade);

// Ejecución original (salida idéntica a la hoja)
recepcion.Atender("Ana Rojas", "GENERAL");
recepcion.Atender("Luis Vaca", "PEDIATRIA");
emergencias.Atender("Marta Suárez", "ODONTOLOGIA");

// Prueba de los 2 cambios solicitados
Console.WriteLine("\n--- Prueba de cambios ---");
recepcion.Atender("Carlos Pérez", "CARDIOLOGIA");

// ==========================================
// PATRÓN 1: FACTORY (Especialidades en un solo lugar)
// ==========================================
record Especialidad(string Nombre, decimal Costo, int DuracionMin);

static class EspecialidadFactory
{
    public static Especialidad Crear(string nombre) => nombre.ToUpper() switch
    {
        "GENERAL" => new Especialidad("GENERAL", 80.00m, 20),
        "PEDIATRIA" => new Especialidad("PEDIATRIA", 100.00m, 30),
        "ODONTOLOGIA" => new Especialidad("ODONTOLOGIA", 225.00m, 45),
        // Cambio 1: CARDIOLOGIA en un solo lugar
        "CARDIOLOGIA" => new Especialidad("CARDIOLOGIA", 200.00m, 40),
        _ => throw new ArgumentException($"Especialidad no válida: {nombre}")
    };
}

// ==========================================
// PATRÓN 2: FACADE (Flujo de registro)
// ==========================================
class RegistroConsultaFacade
{
    public void Registrar(string paciente, Especialidad esp)
    {
        Console.WriteLine($"  Agenda: {esp.DuracionMin} min para {paciente}");
        Console.WriteLine($"  Historia clínica abierta: {paciente}");
        // Cambio 2: nuevo paso antes de cobrar, sin tocar Recepcion ni Emergencias
        Console.WriteLine($"  Seguro: verificado");
        Console.WriteLine($"  Caja: Bs {esp.Costo:0.00} a {paciente}");
        Console.WriteLine($"  Aviso a {paciente}: Su consulta fue registrada");
    }
}

// ==========================================
// CLIENTES: Recepcion y Emergencias
// ==========================================
class Recepcion
{
    private readonly RegistroConsultaFacade _facade;
    public Recepcion(RegistroConsultaFacade facade) => _facade = facade;

    public void Atender(string paciente, string nombreEspecialidad)
    {
        var esp = EspecialidadFactory.Crear(nombreEspecialidad);
        Console.WriteLine($"Recepción: {paciente} - {esp.Nombre}");
        _facade.Registrar(paciente, esp);
    }
}

class Emergencias
{
    private readonly RegistroConsultaFacade _facade;
    public Emergencias(RegistroConsultaFacade facade) => _facade = facade;

    public void Atender(string paciente, string nombreEspecialidad)
    {
        var esp = EspecialidadFactory.Crear(nombreEspecialidad);
        Console.WriteLine($"Emergencia: {paciente} - {esp.Nombre}");
        _facade.Registrar(paciente, esp);
    }
}
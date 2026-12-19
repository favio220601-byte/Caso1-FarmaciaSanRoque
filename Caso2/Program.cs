using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var recepcion = new Recepcion();
var emergencias = new Emergencias();

recepcion.Atender("Ana Rojas", "GENERAL");
recepcion.Atender("Luis Vaca", "PEDIATRIA");
emergencias.Atender("Marta Suárez", "ODONTOLOGIA");

class Recepcion
{
    public void Atender(string paciente, string especialidad)
    {
        decimal costo = 0;
        int duracion = 0;

        if (especialidad == "GENERAL")
        {
            costo = 80.00m;
            duracion = 20;
        }
        else if (especialidad == "PEDIATRIA")
        {
            costo = 100.00m;
            duracion = 30;
        }
        else if (especialidad == "ODONTOLOGIA")
        {
            costo = 225.00m;
            duracion = 45;
        }

        Console.WriteLine($"Recepción: {paciente} - {especialidad}");
        Console.WriteLine($"  Agenda: {duracion} min para {paciente}");
        Console.WriteLine($"  Historia clínica abierta: {paciente}");
        Console.WriteLine($"  Caja: Bs {costo:0.00} a {paciente}");
        Console.WriteLine($"  Aviso a {paciente}: Su consulta fue registrada");
    }
}

class Emergencias
{
    public void Atender(string paciente, string especialidad)
    {
        decimal costo = 0;
        int duracion = 0;

        if (especialidad == "GENERAL")
        {
            costo = 80.00m;
            duracion = 20;
        }
        else if (especialidad == "PEDIATRIA")
        {
            costo = 100.00m;
            duracion = 30;
        }
        else if (especialidad == "ODONTOLOGIA")
        {
            costo = 225.00m;
            duracion = 45;
        }

        Console.WriteLine($"Emergencia: {paciente} - {especialidad}");
        Console.WriteLine($"  Agenda: {duracion} min para {paciente}");
        Console.WriteLine($"  Historia clínica abierta: {paciente}");
        Console.WriteLine($"  Caja: Bs {costo:0.00} a {paciente}");
        Console.WriteLine($"  Aviso a {paciente}: Su consulta fue registrada");
    }
}
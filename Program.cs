using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var farmacia = new Farmacia();
farmacia.Suscribir(new AlertaCompras());
farmacia.Suscribir(new AlertaRegente());

farmacia.Vender("Paracetamol 500 mg", 20, new DescuentoNormal());
farmacia.Vender("Amoxicilina 500 mg", 10, new DescuentoTerceraEdad());
farmacia.Vender("Paracetamol 500 mg", 8, new DescuentoSeguro());
farmacia.Vender("Ibuprofeno 400 mg", 5, new DescuentoEmpleado());

class Producto
{
    public string Nombre = "";
    public decimal Precio;
    public int Stock;
    public int Minimo;
}

// PATRÓN 1: STRATEGY (Descuentos)
interface IEstrategiaDescuento
{
    string NombreTipo { get; }
    decimal CalcularDescuento(decimal importe);
}

class DescuentoNormal : IEstrategiaDescuento
{
    public string NombreTipo => "NORMAL";
    public decimal CalcularDescuento(decimal importe) => 0;
}

class DescuentoTerceraEdad : IEstrategiaDescuento
{
    public string NombreTipo => "TERCERA_EDAD";
    public decimal CalcularDescuento(decimal importe) => importe * 0.20m;
}

class DescuentoSeguro : IEstrategiaDescuento
{
    public string NombreTipo => "SEGURO";
    public decimal CalcularDescuento(decimal importe)
    {
        decimal descuento = importe * 0.70m;
        return descuento > 15 ? 15 : descuento;
    }
}

class DescuentoEmpleado : IEstrategiaDescuento
{
    public string NombreTipo => "EMPLEADO";
    public decimal CalcularDescuento(decimal importe) => importe * 0.10m;
}

// PATRÓN 2: OBSERVER (Alertas de stock bajo)
interface IObservadorStock
{
    void NotificarStockBajo(Producto producto);
}

class AlertaCompras : IObservadorStock
{
    public void NotificarStockBajo(Producto p) =>
        Console.WriteLine($"  [Compras] Pedir reposición de {p.Nombre}: quedan {p.Stock}");
}

class AlertaRegente : IObservadorStock
{
    public void NotificarStockBajo(Producto p) =>
        Console.WriteLine($"  [Regente] Stock bajo de {p.Nombre}");
}

class Farmacia
{
    private readonly List<Producto> productos = new List<Producto>
    {
        new Producto { Nombre = "Paracetamol 500 mg", Precio = 1.50m, Stock = 30, Minimo = 5 },
        new Producto { Nombre = "Amoxicilina 500 mg", Precio = 3.00m, Stock = 12, Minimo = 5 },
        new Producto { Nombre = "Ibuprofeno 400 mg", Precio = 2.00m, Stock = 40, Minimo = 10 },
    };

    private readonly List<IObservadorStock> observadores = new List<IObservadorStock>();

    public void Suscribir(IObservadorStock observador) => observadores.Add(observador);

    private void NotificarStockBajo(Producto p)
    {
        foreach (var obs in observadores)
            obs.NotificarStockBajo(p);
    }

    public void Vender(string nombre, int cantidad, IEstrategiaDescuento estrategia)
    {
        Producto p = productos.Find(x => x.Nombre == nombre)!;
        decimal importe = p.Precio * cantidad;
        decimal descuento = estrategia.CalcularDescuento(importe);
        decimal total = importe - descuento;

        p.Stock -= cantidad;
        Console.WriteLine($"Venta: {cantidad} x {nombre} ({estrategia.NombreTipo}) = Bs {total:0.00}");

        if (p.Stock <= p.Minimo)
            NotificarStockBajo(p);
    }
}
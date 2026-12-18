using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var farmacia = new Farmacia();
farmacia.Vender("Paracetamol 500 mg", 20, "NORMAL");
farmacia.Vender("Amoxicilina 500 mg", 10, "TERCERA_EDAD");
farmacia.Vender("Paracetamol 500 mg", 8, "SEGURO");
farmacia.Vender("Ibuprofeno 400 mg", 5, "EMPLEADO");

class Producto
{
    public string Nombre = "";
    public decimal Precio;
    public int Stock;
    public int Minimo;
}

class Farmacia
{
    private readonly List<Producto> productos = new List<Producto>
    {
        new Producto { Nombre = "Paracetamol 500 mg", Precio = 1.50m, Stock = 30, Minimo = 5 },
        new Producto { Nombre = "Amoxicilina 500 mg", Precio = 3.00m, Stock = 12, Minimo = 5 },
        new Producto { Nombre = "Ibuprofeno 400 mg", Precio = 2.00m, Stock = 40, Minimo = 10 },
    };

    public void Vender(string nombre, int cantidad, string tipoCliente)
    {
        Producto p = productos.Find(x => x.Nombre == nombre)!;
        decimal importe = p.Precio * cantidad;

        decimal descuento = 0;
        if (tipoCliente == "NORMAL")
        {
            descuento = 0;
        }
        else if (tipoCliente == "TERCERA_EDAD")
        {
            descuento = importe * 0.20m;
        }
        else if (tipoCliente == "SEGURO")
        {
            descuento = importe * 0.70m;
            if (descuento > 15) descuento = 15; // el seguro cubre hasta Bs 15 por venta
        }
        else if (tipoCliente == "EMPLEADO")
        {
            descuento = importe * 0.10m;
        }

        decimal total = importe - descuento;
        p.Stock -= cantidad;
        Console.WriteLine($"Venta: {cantidad} x {nombre} ({tipoCliente}) = Bs {total:0.00}");

        if (p.Stock <= p.Minimo)
        {
            Console.WriteLine($"  [Compras] Pedir reposición de {nombre}: quedan {p.Stock}");
            Console.WriteLine($"  [Regente] Stock bajo de {nombre}");
        }
    }
}
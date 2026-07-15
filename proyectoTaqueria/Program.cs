string [] pedidos = ["Tacos de Pastor", "Gringa", "Tacos de Suadero", "Tacos de Bistec", "Horchata"];
int totalAcumulado = 0;
int precio = 0;
foreach (string pedido in pedidos)
{
    if (pedido == "Tacos de Pastor")
    {
        precio = 15;
        Console.WriteLine($"El precio de {pedido} es de {precio} pesos.");
        totalAcumulado += precio;
    }
    else if (pedido == "Gringa") {
        precio = 45;
        Console.WriteLine($"El precio de {pedido} es de {precio} pesos.");
        totalAcumulado += precio;
    }
    else if (pedido == "Tacos de Suadero") {
        precio = 15;
        Console.WriteLine($"El precio de {pedido} es de {precio} pesos.");
        totalAcumulado += precio;
    }
    else if (pedido == "Tacos de Bistec") {
        precio = 15;
        Console.WriteLine($"El precio de {pedido} es de {precio} pesos.");
        totalAcumulado += precio;
    }
    else if (pedido == "Horchata") {
        precio = 20;
        Console.WriteLine($"El precio de {pedido} es de {precio} pesos.");
        totalAcumulado += precio;
    }
}
 Console.WriteLine($"El total es {totalAcumulado} pesos mexicanos");
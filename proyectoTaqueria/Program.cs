string [] productos = ["Taco al pastor", "Taco de suadero", "Taco de bistec", "Gringa", "Horchata"];
int [] precios = [20, 20, 15, 30, 25];
int total = 0;
for (int i = 0; i < productos.Length; i++)
{
    Console.WriteLine($"Producto: {productos[i]} - Precio: {precios[i]}");
    total += precios[i];
}

Console.WriteLine($"El costo total es: {total}");
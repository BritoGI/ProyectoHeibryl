using ProyectoHeibryl;

string nombre;
string marcaCarro;
string rif;
decimal precioCarro;
int opcion = 1;
int opcionCarro = 1;
List<Concesionaria> listaConcesionaria = new List<Concesionaria>();

while (opcion == 1)
{
    Console.WriteLine("Escriba el nombre de la concesionaria");
    nombre = Console.ReadLine();
    Console.WriteLine("Escriba el rif de la concesionaria");
    rif = Console.ReadLine();

    Concesionaria concesionaria = new Concesionaria(nombre, rif);

    while (opcionCarro == 1)
    {
        Console.WriteLine("Escriba la marca del carro");
        marcaCarro = Console.ReadLine();
        Console.WriteLine("Escriba el precio del carro");
        precioCarro = decimal.Parse(Console.ReadLine());
        Carro carro = new Carro();
        carro.Marca = marcaCarro;
        carro.Precio = precioCarro;
        concesionaria.Carro.Add(carro);
        Console.WriteLine("presione 1 para agregar otro carro  presione otro numero para no agregar otro carro");
        opcionCarro = int.Parse(Console.ReadLine());
    }
    opcionCarro = 1;

    listaConcesionaria.Add(concesionaria);

    Console.WriteLine("presione 1 para agregar otra Concesionaria o presione otro numero para salir");
    opcion = int.Parse(Console.ReadLine());
}

foreach (var concesionaria1 in listaConcesionaria)
{
    Console.WriteLine("Concesionaria: " + concesionaria1.Nombre + " Rif: " + concesionaria1.Rif);
    Console.WriteLine("Lista de carros de la Concesionaria: " + concesionaria1.Nombre);
    foreach (var carroLista in concesionaria1.Carro)
    {
        Console.WriteLine("Carro: " + carroLista.Marca + " precio: " + carroLista.Precio);
    }
    Console.WriteLine();
}
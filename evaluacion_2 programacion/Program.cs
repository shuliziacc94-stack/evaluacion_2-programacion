
public class Evaluacion2

{
    static void main ()
    {
        List<string> productos = new List<string>
        {
            "Yerba mate","Limpiavidrios","Papa","Aceite","Escoba","Brocoli","Arroz",
            "Guantes de limpieza","Tomate","Azucar","Esponja","Cebolla","Harina",
            "Desinfectante","Pepino","Fideos","Jabon en polvo","Sal","Calabaza",
            "Galletitas","Trapo de piso","Cafe","Zanahoria","Espinaca","Detergente",
            "Pimiento","Lentejas","Limpiador multiuso","Lechuga"
        };
        //lista de productos
        Console.WriteLine("Cantidad de productos: " + productos.Count);

        //ordenar decendente
        var descendente = productos.OrderByDescending(p => p);
        Console.WriteLine(" \nLista Descendente:");
        foreach (var p in descendente)
            Console.WriteLine(p);

        //ordernar de a - z 
        var filtro = productos
            .Where(p => p.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                     && p.EndsWith("z", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (filtro.Any())
            Console.WriteLine("\nproducto que empieza con A y termina con z: " + filtro.First());
        else
            Console.WriteLine("\nNo hay productos que empieza con A y terminen con z.");


        var ascendente = productos.OrderBy(p => p).ToList();
        Console.WriteLine("\nLista ascendente con indices:");
        for (int i = 0; i < ascendente.Count; i++)
            Console.WriteLine($"{i}: {ascendente[i]}");
    }
}
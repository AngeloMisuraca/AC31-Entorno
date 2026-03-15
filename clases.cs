class Busqueda
{
    public static void lineado()
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("------------------------");
        Console.ResetColor();
    }

    public static void menuDeBusqueda(RootJuego datosJuegos)
    {
        lineado();
        Console.WriteLine("Buscador de videojuegos: ");
        lineado();

        Console.WriteLine("Nombre de consola:");
        string nombreConsola = Console.ReadLine();
        Console.WriteLine("Nombre de genero:");
        string nombreGenero = Console.ReadLine();
        Console.WriteLine("Nombre del juego:");
        string nombreJuego = Console.ReadLine();

        lineado();

        bool hayCoincidencias = false;

        foreach (var juego in datosJuegos.results)
        {
            if (juego.name.Contains(nombreJuego))
            {
                foreach (var consola in juego.parent_platforms)
                {
                    foreach (var genero in juego.genres)
                    {
                        if (consola.platform.name.Contains(nombreConsola) &&
                            genero.name.Contains(nombreGenero))
                        {
                            hayCoincidencias = true;

                            Console.WriteLine(juego.name + " | " + consola.platform.name + " | " + genero.name);

                            Thread.Sleep(1000);
                        }
                    }
                }
            }
        }
    }
}
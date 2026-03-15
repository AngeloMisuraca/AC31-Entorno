using Newtonsoft.Json;

internal class Program
{
    private static void Main(string[] args)
    {

        string url = "https://api.rawg.io/api/platforms?key=032ab31e248442b68758358aa766d32f";
        HttpClient client = new HttpClient();
        string url2 = "https://api.rawg.io/api/genres?key=032ab31e248442b68758358aa766d32f";
        HttpClient client2 = new HttpClient();
        string url3 = "https://api.rawg.io/api/games?key=032ab31e248442b68758358aa766d32f";
        HttpClient client3 = new HttpClient();

        int bucle = 0;
        while (bucle == 0)
        {
            HttpResponseMessage response = client.GetAsync(url).Result;
            string jsonResponse = response.Content.ReadAsStringAsync().Result;
            var plataformas = JsonConvert.DeserializeObject<PlatformResponse>(jsonResponse);

            HttpResponseMessage response2 = client2.GetAsync(url2).Result;
            string jsonResponse2 = response2.Content.ReadAsStringAsync().Result;
            var generos = JsonConvert.DeserializeObject<GenreResponse>(jsonResponse2);

            HttpResponseMessage response3 = client3.GetAsync(url3).Result;
            string jsonResponse3 = response3.Content.ReadAsStringAsync().Result;
            var games = JsonConvert.DeserializeObject<RootJuego>(jsonResponse3);

            System.Console.WriteLine("Que quieres hacer?");
            System.Console.WriteLine("1. Ver lista de consolas");
            System.Console.WriteLine("2. Ver lista de generos");
            System.Console.WriteLine("3. Ver lista de juegos");
            System.Console.WriteLine("4. Buscar un video juego");
            System.Console.WriteLine("0. Salir");
            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Busqueda.lineado();
                    foreach (var consola in plataformas.results)
                    {
                        Console.WriteLine(consola.name);
                        Thread.Sleep(500);
                    }
                    Busqueda.lineado();
                    break;
                case 2:
                    Busqueda.lineado();
                    foreach (var genero in generos.results)
                    {
                        Console.WriteLine(genero.name);
                        Thread.Sleep(500);
                    }
                    Busqueda.lineado();
                    break;
                case 3:
                    Busqueda.lineado();
                    foreach (var game in games.results)
                    {
                        if (game.name != null)
                        {
                            Console.WriteLine(game.name);
                            Thread.Sleep(500);
                        }
                    }
                    Busqueda.lineado();
                    break;
                case 4:
                    Busqueda.menuDeBusqueda(games);
                    break;
                case 0:
                    bucle++;
                    System.Console.WriteLine("saliendo...");
                    break;
                default:
                    System.Console.WriteLine("Opcion no valida");
                    break;
            }
        }
    }
}



using ConsoleTools;
using HSZF_09_Practice.ConsoleClient.HTTPClient;
using HSZF_09_Practice.Shared.DTOs.Director;

namespace HSZF_09_Practice.ConsoleClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Movie DB handler app");

            var client = new Client("http://localhost:3113", new HttpClient());
            client.JsonSerializerSettings.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;

            ConsoleMenu consoleMenu = GetMenu(client);

            consoleMenu.Show();
        }

        private static ConsoleMenu GetMenu(Client client)
        {
            var consoleMenu = new ConsoleMenu();

            consoleMenu
                .Add("Director", GetDirectorSubMenu(client).Show)
                // TODO: Add similar menu items for Actor, Movie, and Role management
                .Add("Query #1: Films with Director Data", () =>
                {
                    FilmsWithDirectorData(client);

                    Console.ReadLine();
                })
                .Add("Query #2: Roles by actors", () =>
                {
                    RolesByActors(client);

                    Console.ReadLine();
                })
                .Add("Query #3: Movies with roles", () =>
                {
                    MoviesWithRoles(client);

                    Console.ReadLine();
                })
                .Add("Query #4: Director stats", () =>
                {
                    DirectorStat(client);

                    Console.ReadLine();
                })
                .Add("Query #5: Actor pairs in same movies", () =>
                {
                    ActorPairsInSameMovies(client);

                    Console.ReadLine();
                })
                .Add("Quit", () =>
                {
                    Environment.Exit(0);
                });
            return consoleMenu;
        }

        private static ConsoleMenu GetDirectorSubMenu(Client client)
        {
            return new ConsoleMenu([], 1)
            .Add("List all", () =>
            {
                foreach (var director in client.PersonListDirectors())
                {
                    Console.WriteLine($"Id: {director.Id}, Name: {director.Name}");
                }

                Console.ReadLine();
            })
            .Add("Create", () =>
            {
                Console.Write("Enter director name: ");
                var name = Console.ReadLine();

                var director = new DirectorCreateDTO
                {
                    Name = name
                };

                client.PersonCreateDirector(director);

                Console.WriteLine($"Director created.");

                Console.ReadLine();
            })
            .Add("Update", () =>
            {
                Console.Write("Enter director Id to update: ");
                var id = int.Parse(Console.ReadLine());

                var existingDirector = client.PersonGetDirector(id);

                if (existingDirector == null)
                {
                    Console.WriteLine("Director not found.");
                    return;
                }

                Console.Write($"Enter new name for director (current: {existingDirector.Name}): ");
                var newName = Console.ReadLine();

                var model = new DirectorEditDTO()
                {
                    Id = existingDirector.Id,
                    Name = newName
                };

                client.PersonUpdateDirector(model);

                Console.WriteLine("Director updated successfully.");

                Console.ReadLine();
            })
            .Add("Delete", () =>
            {
                Console.Write("Enter director Id to delete: ");
                var id = int.Parse(Console.ReadLine());

                client.PersonDeleteDirector(id);

                Console.WriteLine("Director deleted successfully.");
            })
            .Add("Back to main menu", ConsoleMenu.Close);
        }
        private static void ActorPairsInSameMovies(Client client)
        {
            // Query5
            Console.WriteLine("--- Query #5: Actor pairs in same movies ---");

            var actorPairs = client.PersonGetActorPairsInSameMovies();

            foreach (var actor in actorPairs)
            {
                Console.WriteLine(actor);
            }
        }

        private static void DirectorStat(Client client)
        {
            //Query 4
            Console.WriteLine("--- Query #4: DirectorStats ---");

            var directors = client.PersonGetDirectorStat();

            foreach (var director in directors)
            {
                Console.WriteLine("{0} | Number of movies: {1} | AvgRating: {2} | Total Inc.: {3} | Highest Inc.: {4}", director.DirectorName, director.NumberOfMovies, director.AverageRating, director.TotalIncome, director.HighestIncome);
            }
        }

        private static void MoviesWithRoles(Client client)
        {
            // Query 3
            Console.WriteLine("---Query #3: Movies with role numbers over 14 roles  ---");

            var moviesWithRoleNums = client.MovieGetMoviesWithRoles();

            foreach (var movie in moviesWithRoleNums)
            {
                Console.WriteLine("{0} ({1}) Rating: {2} - Role numbers: {3}", movie.Title, movie.DirectorName, movie.Rating, movie.RolesCount);
            }
        }

        private static void RolesByActors(Client client)
        {
            // Query #2
            Console.WriteLine("--- Query #2: Actors with their roles in movies up to role priority 5 --- ");
            var actorsWithRoles = client.RoleGetRolesWithActorsAndMovieTitles();

            foreach (var actor in actorsWithRoles)
            {
                Console.WriteLine("{0} | {1} | {2} | {3}", actor.ActorName, actor.MovieTitle, actor.RoleName, actor.Priority);
            }
        }

        private static void FilmsWithDirectorData(Client client)
        {
            // Query #1.
            Console.WriteLine("--- Query #1: Films with director data --- ");
            var movieDetails = client.MovieList();

            foreach (var movie in movieDetails)
            {
                Console.WriteLine("[{0}] {1} (Director: {2}) - Rating: {3}; Income: {4}", movie.Release.Year, movie.Title, movie.DirectorName, movie.Rating, movie.Income);
            }
        }
    }
}

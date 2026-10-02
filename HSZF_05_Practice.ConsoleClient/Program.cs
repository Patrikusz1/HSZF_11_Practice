using HSZF_05_Practice.BusinessLogic.Interfaces;
using HSZF_05_Practice.BusinessLogic.Services;
using HSZF_05_Practice.DataAccess.Contexts;
using HSZF_05_Practice.DataAccess.Repositories;

namespace HSZF_05_Practice.ConsoleClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Movie DB handler app");

            var context = new MovieDBContext();
            var directorRepository = new DirectorRepository(context);
            var actorRepository = new ActorRepository(context);
            var roleRepository = new RoleRepository(context);
            var movieRepository = new MovieRepository(context);

            var personService = new PersonService(directorRepository, actorRepository, roleRepository);
            var movieService = new MovieService(movieRepository, roleRepository, directorRepository);
            var roleService = new RoleService(roleRepository, actorRepository, movieRepository);

            FilmsWithDirectorData(movieService);

            RolesByActors(roleService);

            RolesByActorsWithEagerLoad(roleService);

            MoviesWithRoles(movieService);

            DirectorStat(personService);

            ActorPairsInSameMovies(personService);

            Console.ReadLine();
        }

        private static void ActorPairsInSameMovies(IPersonService personService)
        {
            // Query5
            Console.WriteLine("--- Query #5: Actor pairs in same movies ---");

            var actorPairs = personService.GetActorPairsInSameMovies();

            foreach (var actor in actorPairs)
            {
                Console.WriteLine(actor);
            }
        }

        private static void DirectorStat(IPersonService personService)
        {
            //Query 4
            Console.WriteLine("--- Query #4: DirectorStats ---");

            var directors = personService.GetDirectorStat();

            foreach (var director in directors)
            {
                Console.WriteLine("{0} | Number of movies: {1} | AvgRating: {2} | Total Inc.: {3} | Highest Inc.: {4}", director.DirectorName, director.NumberOfMovies, director.AverageRating, director.TotalIncome, director.HighestIncome);
            }
        }

        private static void MoviesWithRoles(IMovieService movieService)
        {
            // Query 3
            Console.WriteLine("---Query #3: Movies with role numbers over 14 roles  ---");

            var moviesWithRoleNums = movieService.GetMoviesWithRoles();

            foreach (var movie in moviesWithRoleNums)
            {
                Console.WriteLine("{0} ({1}) Rating: {2} - Role numbers: {3}", movie.Title, movie.DirectorName, movie.Rating, movie.RolesCount);
            }
        }

        private static void RolesByActors(IRoleService roleService)
        {
            // Query #2
            Console.WriteLine("--- Query #2: Actors with their roles in movies up to role priority 5 --- ");
            var actorsWithRoles = roleService.GetRolesByActors();

            foreach (var actor in actorsWithRoles)
            {
                Console.WriteLine("{0} | {1} | {2} | {3}", actor.ActorName, actor.MovieTitle, actor.RoleName, actor.Priority);
            }
        }

        private static void RolesByActorsWithEagerLoad(IRoleService roleService)
        {
            // Query #2
            Console.WriteLine("--- Query #2: Actors with their roles in movies up to role priority 5 --- ");
            Console.WriteLine("\nWith navprops and eager load:");

            var actorsWithRoles2 = roleService.GetRolesByActorsWithEagerLoad();

            foreach (var actor in actorsWithRoles2)
            {
                Console.WriteLine("{0} | {1} | {2} | {3}", actor.ActorName, actor.MovieTitle, actor.RoleName, actor.Priority);
            }
        }

        private static void FilmsWithDirectorData(IMovieService movieService)
        {
            // Query #1.
            Console.WriteLine("--- Query #1: Films with director data --- ");
            var movieDetails = movieService.GetFilmsWithDirectorData();

            foreach (var movie in movieDetails)
            {
                Console.WriteLine("[{0}] {1} (Director: {2}) - Rating: {3}; Income: {4}", movie.Release.Year, movie.Title, movie.DirectorName, movie.Rating, movie.Income);
            }
        }
    }
}

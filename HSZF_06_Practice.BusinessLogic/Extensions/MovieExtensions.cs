using HSZF_06_Practice.BusinessLogic.Models;

namespace HSZF_06_Practice.BusinessLogic.Extensions
{
    public static class MovieExtensions
    {
        public static IEnumerable<MovieWithDirector> CustomFilterBy(this IEnumerable<MovieWithDirector> collection, Predicate<MovieWithDirector> predicate)
        {
            return collection.Where(x => predicate(x));
        }
    }
}

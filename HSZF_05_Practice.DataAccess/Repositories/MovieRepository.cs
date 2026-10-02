using HSZF_05_Practice.DataAccess.Contexts;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.DataAccess.Repositories
{
    public class MovieRepository : RepositoryBase<int, Movie>, IMovieRepository
    {
        public MovieRepository(MovieDBContext context) : base(context)
        {
        }
    }
}

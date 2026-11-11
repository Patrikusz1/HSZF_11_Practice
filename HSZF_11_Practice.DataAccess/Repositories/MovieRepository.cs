using HSZF_11_Practice.DataAccess.Contexts;
using HSZF_11_Practice.DataAccess.Interfaces;
using HSZF_11_Practice.Shared.Entities;

namespace HSZF_11_Practice.DataAccess.Repositories
{
    public class MovieRepository : RepositoryBase<int, Movie>, IMovieRepository
    {
        public MovieRepository(MovieDBContext context) : base(context)
        {
        }
    }
}

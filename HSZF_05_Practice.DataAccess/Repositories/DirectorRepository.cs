using HSZF_05_Practice.DataAccess.Contexts;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.DataAccess.Repositories
{
    public class DirectorRepository : RepositoryBase<int, Director>, IDirectorRepository
    {
        public DirectorRepository(MovieDBContext context) : base(context)
        {
        }
    }
}

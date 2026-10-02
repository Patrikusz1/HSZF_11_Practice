using HSZF_05_Practice.DataAccess.Contexts;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.DataAccess.Repositories
{
    public class RoleRepository : RepositoryBase<int, Role>, IRoleRepository
    {
        public RoleRepository(MovieDBContext context) : base(context)
        {
        }
    }
}

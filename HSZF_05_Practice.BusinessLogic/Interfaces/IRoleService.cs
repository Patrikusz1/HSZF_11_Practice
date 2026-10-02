using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Interfaces
{
    public interface IRoleService
    {
        void Create(Role role);
        void Delete(int id);
        List<Role> GetAll();
        Role? GetById(int id);
        void UpdateRole(Role role);
    }
}
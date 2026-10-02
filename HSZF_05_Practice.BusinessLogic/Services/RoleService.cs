using HSZF_05_Practice.BusinessLogic.Interfaces;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Services
{
    public class RoleService : IRoleService
    {
        IRoleRepository roleRepository;

        public RoleService(IRoleRepository roleRepository) // Dependency Injection
        {
            this.roleRepository = roleRepository;
        }

        public List<Role> GetAll()
        {
            // TODO: check access

            return roleRepository.GetAll().ToList();
        }

        public Role? GetById(int id)
        {
            // TODO: check access

            return roleRepository.GetById(id);
        }

        public void Create(Role role)
        {
            // TODO: check permission

            // TODO: validate data
            if (string.IsNullOrWhiteSpace(role.Name)) // TODO: check length too
            {
                throw new ArgumentException("Role name cannot be empty."); // Or collect into a result object
            }

            // Note: this range is came from the Range attribute in the Role class, but we can also validate it here
            if (role.Priority < 0 || role.Priority > 10)
            {
                throw new ArgumentException("Role priority must be between 0 and 10.");
            }

            // Check actor and movie existence

            var result = roleRepository.Create(role);
            role.Id = result.Id; // Update the Role object with the generated ID

            // TODO: log the creation
        }

        public void UpdateRole(Role role)
        {
            // TODO: check permission

            // Get existing Role to ensure it exists before updating
            var existingRole = roleRepository.GetById(role.Id);

            if (existingRole == null)
            {
                throw new ArgumentException("Role not found.");
            }

            // Copy only the properties that can be updated
            existingRole.Name = role.Name;
            existingRole.Priority = role.Priority;
            existingRole.ActorId = role.ActorId; // We can restrict this if we don't want to allow changing the actor
            existingRole.MovieId = role.MovieId; // We can restrict this if we don't want to allow changing the movie

            // TODO: validate Role data
            if (string.IsNullOrWhiteSpace(existingRole.Name))
            {
                throw new ArgumentException("Role name cannot be empty."); // Or collect into a result object
            }

            // Note: this range is came from the Range attribute in the Role class, but we can also validate it here
            if (role.Priority < 0 || role.Priority > 10)
            {
                throw new ArgumentException("Role priority must be between 0 and 10.");
            }

            var result = roleRepository.Update(existingRole);

            // TODO: log the update
        }

        public void Delete(int id)
        {
            // TODO: check permission

            roleRepository.Delete(id); // now we can delete the role without checking if it exists first, as the repository will handle that and throw an exception if it doesn't exist. This is just an example, in a real application we might want to check if the role exists first and throw a more specific exception.
        }
    }
}

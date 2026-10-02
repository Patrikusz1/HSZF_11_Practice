using HSZF_05_Practice.BusinessLogic.Interfaces;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Services
{
    public class PersonService : IPersonService
    {
        IDirectorRepository directorRepository;
        IActorRepository actorRepository;

        public PersonService(IDirectorRepository directorRepository, IActorRepository actorRepository) // Dependency Injection
        {
            this.directorRepository = directorRepository;
            this.actorRepository = actorRepository;
        }

        #region Director CRUD

        public List<Director> GetAllDirectors()
        {
            // TODO: check permission

            return directorRepository.GetAll().ToList();
        }

        public Director? GetDirectorById(int id)
        {
            // TODO: check permission

            return directorRepository.GetById(id);
        }

        public void CreateDirector(Director director)
        {
            // TODO: check permission

            // TODO: validate director data
            if (string.IsNullOrWhiteSpace(director.Name))
            {
                throw new ArgumentException("Director name cannot be empty."); // Or collect into a result object
            }

            var result = directorRepository.Create(director);
            director.Id = result.Id; // Update the director object with the generated ID

            // TODO: log the creation
        }

        public void UpdateDirector(Director director)
        {
            // TODO: check permission

            // Get existing director to ensure it exists before updating
            var existingDirector = directorRepository.GetById(director.Id);

            if (existingDirector == null)
            {
                throw new ArgumentException("Director not found.");
            }

            // Copy only the properties that can be updated
            existingDirector.Name = director.Name;

            // TODO: validate director data
            if (string.IsNullOrWhiteSpace(existingDirector.Name))
            {
                throw new ArgumentException("Director name cannot be empty."); // Or collect into a result object
            }

            var result = directorRepository.Update(existingDirector);

            // TODO: log the update
        }

        public void DeleteDirector(int id)
        {
            // TODO: check permission

            if (!directorRepository.Exists(id))
            {
                throw new ArgumentException("Director not found.");
            }

            directorRepository.Delete(id);

            // TODO: log the deletion
        }

        #endregion

        #region Actor CRUD

        public List<Actor> GetAllActors()
        {
            // TODO: check permission

            return actorRepository.GetAll().ToList();
        }

        public Actor? GetActorById(int id)
        {
            // TODO: check permission

            return actorRepository.GetById(id);
        }

        public void CreateActor(Actor Actor)
        {
            // TODO: check permission

            // TODO: validate Actor data
            if (string.IsNullOrWhiteSpace(Actor.Name))
            {
                throw new ArgumentException("Actor name cannot be empty."); // Or collect into a result object
            }

            var result = actorRepository.Create(Actor);
            Actor.Id = result.Id; // Update the Actor object with the generated ID

            // TODO: log the creation
        }

        public void UpdateActor(Actor Actor)
        {
            // TODO: check permission

            // Get existing Actor to ensure it exists before updating
            var existingActor = actorRepository.GetById(Actor.Id);

            if (existingActor == null)
            {
                throw new ArgumentException("Actor not found.");
            }

            // Copy only the properties that can be updated
            existingActor.Name = Actor.Name;

            // TODO: validate Actor data
            if (string.IsNullOrWhiteSpace(existingActor.Name))
            {
                throw new ArgumentException("Actor name cannot be empty."); // Or collect into a result object
            }

            var result = actorRepository.Update(existingActor);

            // TODO: log the update
        }

        public void DeleteActor(int id)
        {
            // TODO: check permission

            if (!actorRepository.Exists(id))
            {
                throw new ArgumentException("Actor not found.");
            }

            actorRepository.Delete(id);

            // TODO: log the deletion
        }

        #endregion


    }
}

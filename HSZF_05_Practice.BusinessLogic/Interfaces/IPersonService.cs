using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Interfaces
{
    public interface IPersonService
    {
        #region Director CRUD

        List<Director> GetAllDirectors();
        Director? GetDirectorById(int id);
        void CreateDirector(Director director);
        void UpdateDirector(Director director);
        void DeleteDirector(int id);

        #endregion

        #region Actor CRUD

        List<Actor> GetAllActors();
        Actor? GetActorById(int id);
        void CreateActor(Actor Actor);
        void UpdateActor(Actor Actor);
        void DeleteActor(int id);

        #endregion
    }
}
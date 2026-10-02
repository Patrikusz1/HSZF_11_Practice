using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Interfaces
{
    public interface IMovieService
    {
        void Create(Movie movie);
        void Delete(int id);
        List<Movie> GetAll();
        Movie? GetById(int id);
        void UpdateMovie(Movie movie);
    }
}
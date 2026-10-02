using HSZF_05_Practice.BusinessLogic.Interfaces;
using HSZF_05_Practice.DataAccess.Interfaces;
using HSZF_05_Practice.Shared.Entities;

namespace HSZF_05_Practice.BusinessLogic.Services
{
    public class MovieService : IMovieService
    {
        IMovieRepository movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            this.movieRepository = movieRepository;
        }

        public List<Movie> GetAll()
        {
            // TODO: check permission

            return movieRepository.GetAll().ToList();
        }

        public Movie? GetById(int id)
        {
            // TODO: check permission

            return movieRepository.GetById(id);
        }

        public void Create(Movie movie)
        {
            // TODO: check permission

            // TODO: validate data
            if (string.IsNullOrWhiteSpace(movie.Title)) // TODO: check length too
            {
                throw new ArgumentException("Movie title cannot be empty."); // Or collect into a result object
            }

            // Note: this range is came from the Range attribute in the Movie class, but we can also validate it here
            if (movie.Income < 0 || movie.Income > 1000000)
            {
                throw new ArgumentException("Movie income must be between 0 and 1,000,000.");
            }

            var result = movieRepository.Create(movie);
            movie.Id = result.Id; // Update the Movie object with the generated ID

            // TODO: log the creation
        }

        public void UpdateMovie(Movie movie)
        {
            // TODO: check permission

            // Get existing Movie to ensure it exists before updating
            var existingMovie = movieRepository.GetById(movie.Id);

            if (existingMovie == null)
            {
                throw new ArgumentException("Movie not found.");
            }

            // Copy only the properties that can be updated
            existingMovie.Title = movie.Title;
            existingMovie.Income = movie.Income;
            existingMovie.Rating = movie.Rating;
            existingMovie.Release = movie.Release;
            existingMovie.DirectorId = movie.DirectorId; // We can restrict this if we don't want to allow changing the director

            // TODO: validate Movie data
            if (string.IsNullOrWhiteSpace(existingMovie.Title))
            {
                throw new ArgumentException("Movie name cannot be empty."); // Or collect into a result object
            }

            // Note: this range is came from the Range attribute in the Movie class, but we can also validate it here
            if (movie.Income < 0 || movie.Income > 1000000)
            {
                throw new ArgumentException("Movie income must be between 0 and 1,000,000.");
            }

            var result = movieRepository.Update(existingMovie);

            // TODO: log the update
        }

        public void Delete(int id)
        {
            // TODO: check permission

            movieRepository.Delete(id); // now we can delete the movie without checking if it exists first, as the repository will handle that and throw an exception if it doesn't exist. This is just an example, in a real application we might want to check if the movie exists first and throw a more specific exception.
        }
    }
}

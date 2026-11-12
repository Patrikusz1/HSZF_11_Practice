using HSZF_11_Practice.BusinessLogic.Models;
using HSZF_11_Practice.Shared.DTOs;
using HSZF_11_Practice.Shared.Entities;
using HSZF_11_Practice.Shared.Models.Listing;

namespace HSZF_11_Practice.BusinessLogic.Interfaces
{
    public interface IMovieService
    {
        void Create(MovieEditDTO movie);
        void Delete(int id);
        List<Movie> GetAll();
        Movie? GetById(int id);
        void UpdateMovie(MovieEditDTO movie);
        /// <summary>
        /// Query 1: Get films with director data, ordered by release year and then by rating descending.
        /// </summary>
        /// <returns></returns>
        List<MovieWithDirector> GetFilmsWithDirectorData();
        /// <summary>
        /// Query 1: Get films with director data, ordered by release year and then by rating descending where it can be filtered by given <paramref name="filter"/> param.
        /// </summary>
        /// <returns></returns>
        List<MovieWithDirector> GetFilmsWithDirectorData(Predicate<MovieWithDirector> filter);
        /// <summary>
        /// Query 3: Get movies with role numbers over 14 roles, including director name and rating.
        /// </summary>
        /// <returns></returns>
        List<DetailedMovieDTO> GetMoviesWithRoles();
        List<MovieListingDTO> GetAllForListing(MovieListingConfigurator? cfg = null);
        MovieCommonDataDTO? GetCommonDataById(int id);
    }
}
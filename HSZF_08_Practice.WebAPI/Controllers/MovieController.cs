using HSZF_08_Practice.BusinessLogic.Interfaces;
using HSZF_08_Practice.Shared.DTOs;
using HSZF_08_Practice.Shared.Entities;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HSZF_08_Practice.WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        readonly IMovieService movieService;

        public MovieController(IMovieService movieService) // DI with IoC
        {
            this.movieService = movieService;
        }

        // GET: /<MovieController>
        [HttpGet]
        public IEnumerable<MovieListingDTO> Get()
        {
            return movieService.GetAllForListing();
        }

        // GET /<MovieController>/5
        [HttpGet("{id}")]
        public MovieCommonDataDTO? Get(int id)
        {
            return movieService.GetCommonDataById(id);
        }

        // POST /<MovieController>
        [HttpPost]
        public void Post([FromBody] Movie movie)
        {
            movieService.Create(movie);
        }

        // PUT /<MovieController>
        [HttpPut]
        public void Put([FromBody] Movie movie)
        {
            movieService.UpdateMovie(movie);
        }

        // DELETE /<MovieController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            movieService.Delete(id);
        }
    }
}

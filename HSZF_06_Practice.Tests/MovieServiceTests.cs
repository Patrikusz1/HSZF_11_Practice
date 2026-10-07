using HSZF_06_Practice.BusinessLogic.Services;
using HSZF_06_Practice.DataAccess.Interfaces;
using HSZF_06_Practice.Shared.Entities;
using Moq;
using NUnit.Framework;

namespace HSZF_06_Practice.Tests
{
    [TestFixture]
    public class MovieServiceTests
    {
        [Test]
        public void GetAllTest()
        {
            // Arrange
            var expectedMovies = new List<Movie>()
            {
                new Movie { Id = 1, Title = "Movie 1", Income = 1000000, Rating = 8.5, Release = new DateTime(2020, 1, 1), DirectorId = 1 },
                new Movie { Id = 2, Title = "Movie 2", Income = 2000000, Rating = 7.5, Release = new DateTime(2021, 1, 1), DirectorId = 2 }
            };

            var movieRepository = new Mock<IMovieRepository>();
            movieRepository.Setup(m => m.GetAll()).Returns(expectedMovies.AsQueryable());

            // Actually not used in this test, but we need to provide them to the constructor
            var roleRepository = new Mock<IRoleRepository>();
            var directorRepository = new Mock<IDirectorRepository>();

            var service = new MovieService(movieRepository.Object, roleRepository.Object, directorRepository.Object);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.That(result.Count, Is.EqualTo(expectedMovies.Count));
            CollectionAssert.AreEqual(expectedMovies, result); // This checks also the same count
            movieRepository.Verify(x => x.GetAll(), Times.Once);
            movieRepository.VerifyNoOtherCalls();
            roleRepository.VerifyNoOtherCalls();
            directorRepository.VerifyNoOtherCalls();
        }

        [TestCase("a", 2026, 0, 1, 2)]
        [TestCase("aasdf as fasf asf asf asf dasfd asdf asdf asdf asdf asdf asdf asdf asdf as fdasdf safd sad fsadf sa fdaasdf as fasf asf asf asf dasfd asdf asdf asdf asdf asdf asdf asdf asdf as fdasdf safd sad fsadf sa fdsdfgsgfdsgsdfgsdgertwertweertret", 2026, 10000, 10, 1)]
        public void CreateWithSuccessTest(string title, int releaseYear, double income, double rating, int directorId)
        {
            // Arrange
            var movieRepository = new Mock<IMovieRepository>();
            var roleRepository = new Mock<IRoleRepository>();
            var directorRepository = new Mock<IDirectorRepository>();
            var service = new MovieService(movieRepository.Object, roleRepository.Object, directorRepository.Object);

            // Simple model for create
            var movieForCreate = new Movie
            {
                Title = title,
                Release = new DateTime(releaseYear, 1, 1),
                Income = income,
                Rating = rating,
                DirectorId = directorId
            };
            int movieIdBeforeCreate = movieForCreate.Id;

            // Imitate repo behaviour
            var nextId = new Random().Next(1, 1000);
            movieRepository.Setup(m => m.Create(It.IsAny<Movie>())).Returns<Movie>(m =>
            {
                movieForCreate.Id = nextId;
                return movieForCreate;
            });

            // Act
            service.Create(movieForCreate); // This will call the repository's Create method, which will set the Id of movieForCreate

            // Assert
            Assert.That(movieForCreate.Id, Is.Not.EqualTo(movieIdBeforeCreate));
            movieRepository.Verify(m => m.Create(It.IsAny<Movie>()), Times.Once);
            movieRepository.VerifyNoOtherCalls();
            roleRepository.VerifyNoOtherCalls();
            directorRepository.VerifyNoOtherCalls();
        }
    }
}

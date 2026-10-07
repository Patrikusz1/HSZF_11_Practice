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
    }
}

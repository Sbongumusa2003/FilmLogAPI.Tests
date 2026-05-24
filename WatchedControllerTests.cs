using FilmLogAPI.Controllers;
using FilmLogAPI.Models;
using FilmLogAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace FilmLogAPI.Tests
{
    public class WatchedControllerTests
    {
        
        private static WatchedController CreateController(
            Mock<IWatchedRepository> watchedRepoMock,
            Mock<IWatchlistRepository>? watchlistRepoMock = null)
        {
            watchlistRepoMock ??= new Mock<IWatchlistRepository>();

            var controller = new WatchedController(
                watchedRepoMock.Object,
                watchlistRepoMock.Object);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };

            return controller;
        }

        [Fact]
        public async Task GetWatchedList_ReturnsOk_WithMovies()
        {
            var watchedItems = new List<WatchedItem>
            {
                new WatchedItem { Id = 1, Title = "Inception",   ImdbID = "tt1375666",
                                  UserId = 1, TimesWatched = 2 },
                new WatchedItem { Id = 2, Title = "Interstellar", ImdbID = "tt0816692",
                                  UserId = 1, TimesWatched = 1 }
            };

            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.GetByUserIdAsync(1))
                .ReturnsAsync(watchedItems);

            var controller = CreateController(mockRepo);
            var result = await controller.GetWatchedList();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<List<WatchedItem>>(okResult.Value);
            Assert.Equal(2, returned.Count);
        }

        [Fact]
        public async Task GetWatchedList_ReturnsOk_WithEmptyList()
        {
            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.GetByUserIdAsync(1))
                .ReturnsAsync(new List<WatchedItem>());

            var controller = CreateController(mockRepo);
            var result = await controller.GetWatchedList();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<List<WatchedItem>>(okResult.Value);
            Assert.Empty(returned);
        }

        [Fact]
        public async Task RemoveFromWatched_ReturnsNoContent_WhenFound()
        {
            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.DeleteAsync(1, 1))
                .ReturnsAsync(true);

            var controller = CreateController(mockRepo);
            var result = await controller.RemoveFromWatched(1);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task RemoveFromWatched_ReturnsNotFound_WhenMovieMissing()
        {
            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.DeleteAsync(99, 1))
                .ReturnsAsync(false);

            var controller = CreateController(mockRepo);
            var result = await controller.RemoveFromWatched(99);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task ResetTimesWatched_ReturnsOk_WhenFound()
        {
            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.ResetTimesWatchedAsync(1, 1))
                .ReturnsAsync(true);

            var controller = CreateController(mockRepo);
            var result = await controller.ResetTimesWatched(1);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task ResetTimesWatched_ReturnsNotFound_WhenMissing()
        {
            var mockRepo = new Mock<IWatchedRepository>();
            mockRepo
                .Setup(r => r.ResetTimesWatchedAsync(99, 1))
                .ReturnsAsync(false);

            var controller = CreateController(mockRepo);
            var result = await controller.ResetTimesWatched(99);
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
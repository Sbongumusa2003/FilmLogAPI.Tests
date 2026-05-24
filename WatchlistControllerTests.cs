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
    public class WatchlistControllerTests
    {
        private static WatchlistController CreateController(
            Mock<IWatchlistRepository> repoMock)
        {
            var controller = new WatchlistController(repoMock.Object);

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
        public async Task GetWatchlist_ReturnsOk_WithItems()
        {
            var items = new List<WatchlistItem>
            {
                new WatchlistItem { Id = 1, Title = "The Dark Knight",
                                    ImdbID = "tt0468569", UserId = 1 }
            };

            var mockRepo = new Mock<IWatchlistRepository>();
            mockRepo
                .Setup(r => r.GetByUserIdAsync(1))
                .ReturnsAsync(items);

            var controller = CreateController(mockRepo);
            var result = await controller.GetWatchlist();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<List<WatchlistItem>>(okResult.Value);
            Assert.Single(returned);
        }

        [Fact]
        public async Task GetWatchlist_ReturnsOk_WithEmptyList()
        {
            var mockRepo = new Mock<IWatchlistRepository>();
            mockRepo
                .Setup(r => r.GetByUserIdAsync(1))
                .ReturnsAsync(new List<WatchlistItem>());

            var controller = CreateController(mockRepo);
            var result = await controller.GetWatchlist();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<List<WatchlistItem>>(okResult.Value);
            Assert.Empty(returned);
        }

        [Fact]
        public async Task RemoveFromWatchlist_ReturnsNoContent_WhenFound()
        {
            var mockRepo = new Mock<IWatchlistRepository>();
            mockRepo
                .Setup(r => r.DeleteByIdAsync(1, 1))
                .ReturnsAsync(true);

            var controller = CreateController(mockRepo);
            var result = await controller.RemoveFromWatchlist(1);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task RemoveFromWatchlist_ReturnsNotFound_WhenMissing()
        {
            var mockRepo = new Mock<IWatchlistRepository>();
            mockRepo
                .Setup(r => r.DeleteByIdAsync(1, 99))
                .ReturnsAsync(false);

            var controller = CreateController(mockRepo);
            var result = await controller.RemoveFromWatchlist(99);
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
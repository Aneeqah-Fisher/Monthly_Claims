using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using MonthlyClaims.Controllers;
using MonthlyClaims.Data;
using MonthlyClaims.Hubs;
using MonthlyClaims.Models;
using MonthlyClaims.Services;
using MonthlyClaims.ViewModels;

namespace MonthlyClaims.Tests
{
    public class ClaimsControllerTests
    {
        private readonly AppDbContext _context;
        private readonly ClaimsController _controller;

        public ClaimsControllerTests()
        {
            // Setup an in-memory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            _context = new AppDbContext(options);

            // Mock dependencies
            var logger = new Mock<ILogger<ClaimsController>>();
            var fileService = new Mock<FileService>();
            var hub = new Mock<IHubContext<StatusHub>>();

            // Match your real constructor (4 parameters)
            _controller = new ClaimsController(
                _context,
                fileService.Object,
                hub.Object,
                logger.Object
            );
        }

        [Fact]
        public async Task SubmitClaim_Should_SaveClaim_When_ModelIsValid()
        {
            // Arrange
            var model = new ClaimViewModel
            {
                HoursWorked = 10,
                HourlyRate = 100,
                AdditionalNotes = "Unit test claim"
            };

            IFormFile? document = null;

            // Act
            var result = await _controller.SubmitClaim(model, document);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("MyClaims", redirect.ActionName);

            var savedClaim = await _context.Claims.FirstOrDefaultAsync();
            Assert.NotNull(savedClaim);
            Assert.Equal(1000, savedClaim.TotalAmount);
        }
    }
}



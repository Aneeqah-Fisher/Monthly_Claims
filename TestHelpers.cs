using Microsoft.AspNetCore.Identity;
using Moq;
using MonthlyClaims.Models;

namespace MonthlyClaims.Tests
{
    public static class TestHelpers
    {
        public static Mock<UserManager<ApplicationUser>> CreateMockUserManager()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            var mgr = new Mock<UserManager<ApplicationUser>>(
                store.Object, null, null, null, null, null, null, null, null
            );

            var testUser = new ApplicationUser
            {
                Id = "123",
                UserName = "testuser",
                FullName = "Test User"
            };

            mgr.Setup(x => x.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
               .ReturnsAsync(testUser);

            return mgr;
        }
    }
}


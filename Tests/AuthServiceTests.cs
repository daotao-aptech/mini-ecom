using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using mini_ecom.Server.Data;
using mini_ecom.Server.Services;
using mini_ecom.Shared;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace mini_ecom.Tests
{
    public class AuthServiceTests
    {
        private DataContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            return new DataContext(options);
        }

        private IConfiguration GetConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"AppSettings:Token", "this is a very long and super secret key that is at least 64 characters long for jwt token generation"}
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            return configuration;
        }

        [Fact]
        public async Task Register_ShouldReturnSuccess_WhenUserDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);
            var user = new User { Email = "test@example.com", Username = "testuser" };
            var password = "password123";

            // Act
            var result = await authService.Register(user, password);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Registration successful!", result.Message);
            Assert.True(context.Users.Any(u => u.Email == "test@example.com"));
        }

        [Fact]
        public async Task Register_ShouldReturnFailure_WhenUserAlreadyExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);
            var existingUser = new User { Email = "test@example.com", Username = "existinguser" };
            await authService.Register(existingUser, "password123"); // Register once

            var newUser = new User { Email = "test@example.com", Username = "newuser" };
            var password = "newpassword";

            // Act
            var result = await authService.Register(newUser, password);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("User already exists.", result.Message);
        }

        [Fact]
        public async Task Login_ShouldReturnToken_WhenCredentialsAreValid()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);
            var user = new User { Email = "test@example.com", Username = "testuser" };
            var password = "password123";
            await authService.Register(user, password); // Register user first

            // Act
            var result = await authService.Login("test@example.com", password);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Login_ShouldReturnFailure_WhenUserNotFound()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);

            // Act
            var result = await authService.Login("nonexistent@example.com", "password123");

            // Assert
            Assert.False(result.Success);
            Assert.Equal("User not found.", result.Message);
        }

        [Fact]
        public async Task Login_ShouldReturnFailure_WhenPasswordIsIncorrect()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);
            var user = new User { Email = "test@example.com", Username = "testuser" };
            await authService.Register(user, "correctpassword");

            // Act
            var result = await authService.Login("test@example.com", "wrongpassword");

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Wrong password.", result.Message);
        }

        [Fact]
        public async Task UserExists_ShouldReturnTrue_WhenUserExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);
            var user = new User { Email = "test@example.com", Username = "testuser" };
            await authService.Register(user, "password123");

            // Act
            var result = await authService.UserExists("test@example.com");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UserExists_ShouldReturnFalse_WhenUserDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var configuration = GetConfiguration();
            var authService = new AuthService(context, configuration);

            // Act
            var result = await authService.UserExists("nonexistent@example.com");

            // Assert
            Assert.False(result);
        }
    }
}
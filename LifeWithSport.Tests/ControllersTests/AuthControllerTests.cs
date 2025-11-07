using System.Collections.Generic;
using System.Threading.Tasks;
using LifeWithSport.Api.Controllers;
using LifeWithSport.Api.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace LifeWithSport.Tests.ControllersTests;

public class AuthControllerTests
{
    private readonly Mock<UserManager<IdentityUser>> _userManagerMock;
    private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _userManagerMock = new Mock<UserManager<IdentityUser>>(
            Mock.Of<IUserStore<IdentityUser>>(), null!, null!, null!, null!, null!, null!, null!, null!);
        _roleManagerMock = new Mock<RoleManager<IdentityRole>>(
            Mock.Of<IRoleStore<IdentityRole>>(), null!, null!, null!, null!);
        _configurationMock = new Mock<IConfiguration>();
        _controller = new AuthController(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _configurationMock.Object);
    }

    [Fact]
    public async Task Register_ReturnsOkResult_WithValidData()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "TestPassword123",
            Role = "User"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email, EmailConfirmed = true };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, registerDto.Role)).ReturnsAsync(IdentityResult.Success);

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("test-key-of-sufficient-length-for-hs256-algorithm");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(registerDto.Email, response.Email);
        Assert.Equal(registerDto.Role, response.Role);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenUserAlreadyExists()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "existing@example.com",
            Password = "TestPassword123",
            Role = "User"
        };

        var existingUser = new IdentityUser { Email = registerDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync(existingUser);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
        Assert.Equal("User with this email already exists", response.ErrorMessage);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenCreateUserFails()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "weak",
            Role = "User"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password too weak" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
        Assert.Contains("Password too weak", response.ErrorMessage);
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WithValidCredentials()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        var user = new IdentityUser { Id = "user-id", Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(loginDto.Email, response.Email);
        Assert.Equal("User", response.Role);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "nonexistent@example.com",
            Password = "password"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync((IdentityUser?)null);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(unauthorizedResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Invalid email or password", response.ErrorMessage);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordIsInvalid()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "wrongpassword"
        };

        var user = new IdentityUser { Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(false);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(unauthorizedResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Invalid email or password", response.ErrorMessage);
    }

    [Fact]
    public async Task Register_CreatesRole_WhenRoleDoesNotExist()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "TestPassword123",
            Role = "NewRole"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email, EmailConfirmed = true };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(false);
        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityRole>())).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, registerDto.Role)).ReturnsAsync(IdentityResult.Success);

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        _roleManagerMock.Verify(x => x.CreateAsync(It.Is<IdentityRole>(r => r.Name == registerDto.Role)), Times.Once);
        _userManagerMock.Verify(x => x.AddToRoleAsync(user, registerDto.Role), Times.Once);
    }
    [Fact]
    public async Task Register_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        RegisterUserDto? registerDto = null;

        // Act
        var result = await _controller.Register(registerDto!);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestResult>(actionResult.Result);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithEmptyEmail()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "",
            Password = "TestPassword123",
            Role = "User"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email is required" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithEmptyPassword()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "",
            Role = "User"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password is required" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithEmptyRole()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "TestPassword123",
            Role = ""
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Role is required" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenRoleCreationFails()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "TestPassword123",
            Role = "NewRole"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(false);
        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityRole>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Role creation failed" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert - This should fail during role assignment
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenAddToRoleFails()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "TestPassword123",
            Role = "User"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<IdentityUser>(), registerDto.Role))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Failed to add to role" }));

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WithNullDto()
    {
        // Arrange
        LoginDto? loginDto = null;

        // Act
        var result = await _controller.Login(loginDto!);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestResult>(actionResult.Result);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithEmptyEmail()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "",
            Password = "password"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync((IdentityUser?)null);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(unauthorizedResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Invalid email or password", response.ErrorMessage);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithEmptyPassword()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = ""
        };

        var user = new IdentityUser { Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(false);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(unauthorizedResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Invalid email or password", response.ErrorMessage);
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WithMultipleRoles()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        var user = new IdentityUser { Id = "user-id", Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User", "Admin" });

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("User", response.Role); // Should take first role
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WithNoRoles()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        var user = new IdentityUser { Id = "user-id", Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string>());

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("User", response.Role); // Default role
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WhenUserManagerThrowsException()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "TestPassword123"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email))
            .ThrowsAsync(new System.Exception("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _controller.Login(loginDto));
    }

    [Fact]
    public async Task Register_ReturnsOkResult_WithSpecialCharactersInEmail()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test+tag@example.com",
            Password = "TestPassword123",
            Role = "User"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email, EmailConfirmed = true };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, registerDto.Role)).ReturnsAsync(IdentityResult.Success);

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(registerDto.Email, response.Email);
    }

    [Fact]
    public async Task Register_ReturnsOkResult_WithLongPassword()
    {
        // Arrange
        var longPassword = new string('A', 128); // Very long password
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = longPassword,
            Role = "User"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email, EmailConfirmed = true };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, registerDto.Role)).ReturnsAsync(IdentityResult.Success);

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WithCaseSensitiveEmail()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "Test@Example.Com", // Different case
            Password = "TestPassword123"
        };

        var user = new IdentityUser { Id = "user-id", Email = "test@example.com" }; // Lower case in DB

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(user.Email, response.Email); // Should return DB email
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithDuplicateEmailDifferentCase()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "Test@Example.Com", // Different case
            Password = "TestPassword123",
            Role = "User"
        };

        var existingUser = new IdentityUser { Email = "test@example.com" }; // Lower case in DB

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync(existingUser);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(badRequestResult.Value);
        Assert.False(response.Success);
        Assert.Equal("User with this email already exists", response.ErrorMessage);
    }

    [Fact]
    public async Task Register_ReturnsOkResult_WithAdminRole()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "admin@example.com",
            Password = "AdminPassword123",
            Role = "Admin"
        };

        var user = new IdentityUser { UserName = registerDto.Email, Email = registerDto.Email, EmailConfirmed = true };

        _userManagerMock.Setup(x => x.FindByEmailAsync(registerDto.Email)).ReturnsAsync((IdentityUser?)null);
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(x => x.RoleExistsAsync(registerDto.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, registerDto.Role)).ReturnsAsync(IdentityResult.Success);

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Register(registerDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Admin", response.Role);
    }

    [Fact]
    public async Task Login_ReturnsOkResult_WithAdminRole()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "admin@example.com",
            Password = "AdminPassword123"
        };

        var user = new IdentityUser { Id = "admin-id", Email = loginDto.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(user, loginDto.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

        var jwtSectionMock = new Mock<IConfigurationSection>();
        jwtSectionMock.Setup(x => x["Key"]).Returns("a-very-long-test-key-that-is-at-least-128-bits-in-length-for-jwt-signing");
        jwtSectionMock.Setup(x => x["Issuer"]).Returns("test-issuer");
        jwtSectionMock.Setup(x => x["Audience"]).Returns("test-audience");
        _configurationMock.Setup(x => x.GetSection("Jwt")).Returns(jwtSectionMock.Object);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var actionResult = Assert.IsType<ActionResult<AuthResponseDto>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuthResponseDto>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Admin", response.Role);
    }
}
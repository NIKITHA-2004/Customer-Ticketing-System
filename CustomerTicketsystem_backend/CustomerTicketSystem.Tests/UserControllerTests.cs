using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CustomerTicketingSystem.Controllers;
using CustomerTicketingSystem.DTOs.UserDto;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CustomerTicketingSystem.Tests.Controllers
{
    [TestFixture]
    public class UserControllerTests
    {
        private Mock<IUserRepository> _mockUserRepo;
        private Mock<ILogger<UserController>> _mockLogger;
        private UserController _controller;

        [SetUp]
        public void Setup()
        {
            _mockUserRepo = new Mock<IUserRepository>();
            _mockLogger = new Mock<ILogger<UserController>>();
            _controller = new UserController(_mockUserRepo.Object, _mockLogger.Object);
        }


        [Test]
        public async Task GetAllUsers_ReturnsOk_WithUsers()
        {
            var users = new List<User>
            {
                new User { UserId = 1, Name = "John", Email = "john@mail.com", Role = "Admin" }
            };
            _mockUserRepo.Setup(r => r.GetAllUsersAsync()).ReturnsAsync(users);

            var result = await _controller.GetAllUsers();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetAllUsers_ReturnsServerError_OnException()
        {
            _mockUserRepo.Setup(r => r.GetAllUsersAsync()).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.GetAllUsers();

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var status = result as ObjectResult;
            Assert.That(status.StatusCode, Is.EqualTo(500));
        }


        [Test]
        public async Task UpdateUserStatus_ReturnsNotFound_WhenMissing()
        {
            _mockUserRepo.Setup(r => r.GetUserByIdAsync(1)).ReturnsAsync((User)null);

            var result = await _controller.UpdateUserStatus(1, new UpdateUserDto { IsActive = true });

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task UpdateUserStatus_ReturnsOk_WhenUpdated()
        {
            var user = new User { UserId = 1, IsActive = false };
            _mockUserRepo.Setup(r => r.GetUserByIdAsync(1)).ReturnsAsync(user);

            var result = await _controller.UpdateUserStatus(1, new UpdateUserDto { IsActive = true });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task UpdateUserStatus_ReturnsServerError_OnException()
        {
            _mockUserRepo.Setup(r => r.GetUserByIdAsync(1)).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.UpdateUserStatus(1, new UpdateUserDto { IsActive = true });

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var status = result as ObjectResult;
            Assert.That(status.StatusCode, Is.EqualTo(500));
        }
    }
}

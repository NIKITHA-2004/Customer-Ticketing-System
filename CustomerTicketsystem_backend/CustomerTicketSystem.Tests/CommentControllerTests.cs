using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using CustomerTicketingSystem.Controllers;
using CustomerTicketingSystem.DTOs.CommentDto;
using CustomerTicketingSystem.DTOs.CommentDtos;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CustomerTicketingSystem.Tests.Controllers
{
    [TestFixture]
    public class CommentControllerTests
    {
        private Mock<ICommentRepository> _mockCommentRepo;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<CommentController>> _mockLogger;
        private CommentController _controller;

        [SetUp]
        public void Setup()
        {
            _mockCommentRepo = new Mock<ICommentRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<CommentController>>();
            _controller = new CommentController(_mockCommentRepo.Object, _mockMapper.Object, _mockLogger.Object);
        }

        //  Helper to mock user identity for controller actions
        private void SetUserContext(int userId = 1, string role = "Admin")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }


        [Test]
        public async Task GetComments_ReturnsNotFound_WhenEmpty()
        {
            _mockCommentRepo.Setup(r => r.GetCommentsByTicketIdAsync(1))
                .ReturnsAsync(new List<Comment>());

            var result = await _controller.GetComments(1);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task GetComments_ReturnsOk_WithComments()
        {
            var comments = new List<Comment> { new Comment { CommentId = 1, Message = "Test" } };
            _mockCommentRepo.Setup(r => r.GetCommentsByTicketIdAsync(1)).ReturnsAsync(comments);
            _mockMapper.Setup(m => m.Map<IEnumerable<CommentDto>>(comments)).Returns(new List<CommentDto>());

            var result = await _controller.GetComments(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

  

        [Test]
        public async Task AddComment_ReturnsOk_WhenSuccess()
        {
            SetUserContext(1, "Agent");

            var dto = new CreateCommentDto { TicketId = 1, Message = "Hello" };

            _mockCommentRepo.Setup(r => r.AddCommentAsync(It.IsAny<Comment>()))
                .Returns(Task.CompletedTask);
            _mockCommentRepo.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var result = await _controller.AddComment(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = result as OkObjectResult;
            Assert.That(ok.Value, Is.Not.Null);
        }

        [Test]
        public async Task AddComment_ReturnsServerError_OnException()
        {
            SetUserContext(1, "Agent");

            var dto = new CreateCommentDto { TicketId = 1, Message = "Hello" };
            _mockCommentRepo.Setup(r => r.AddCommentAsync(It.IsAny<Comment>()))
                .ThrowsAsync(new Exception("DB Error"));

            var result = await _controller.AddComment(dto);

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var obj = result as ObjectResult;
            Assert.That(obj.StatusCode, Is.EqualTo(500));
        }

     

        [Test]
        public async Task UpdateComment_ReturnsNotFound_WhenMissing()
        {
            SetUserContext(1, "Agent");
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1))
                .ReturnsAsync((Comment)null);

            var result = await _controller.UpdateComment(1, new UpdateCommentDto { Message = "Updated" });

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task UpdateComment_ReturnsForbidden_WhenUnauthorized()
        {
            SetUserContext(99, "Agent");

            var comment = new Comment { CommentId = 1, UserId = 1, Message = "Old" };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);

            var result = await _controller.UpdateComment(1, new UpdateCommentDto { Message = "New" });

            Assert.That(result, Is.InstanceOf<ForbidResult>());
        }

        [Test]
        public async Task UpdateComment_ReturnsOk_WhenUpdated()
        {
            SetUserContext(1, "Admin");

            var comment = new Comment { CommentId = 1, UserId = 1, Message = "Old" };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);
            _mockCommentRepo.Setup(r => r.UpdateCommentAsync(comment)).ReturnsAsync(true);

            var result = await _controller.UpdateComment(1, new UpdateCommentDto { Message = "New" });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task UpdateComment_ReturnsBadRequest_WhenUpdateFails()
        {
            SetUserContext(1, "Admin");

            var comment = new Comment { CommentId = 1, UserId = 1, Message = "Old" };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);
            _mockCommentRepo.Setup(r => r.UpdateCommentAsync(comment)).ReturnsAsync(false);

            var result = await _controller.UpdateComment(1, new UpdateCommentDto { Message = "New" });

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

       

        [Test]
        public async Task DeleteComment_ReturnsNotFound_WhenMissing()
        {
            SetUserContext(1, "Admin");
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1))
                .ReturnsAsync((Comment)null);

            var result = await _controller.DeleteComment(1);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task DeleteComment_ReturnsForbidden_WhenUnauthorized()
        {
            SetUserContext(2, "Agent");
            var comment = new Comment { CommentId = 1, UserId = 1 };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);

            var result = await _controller.DeleteComment(1);

            Assert.That(result, Is.InstanceOf<ForbidResult>());
        }

        [Test]
        public async Task DeleteComment_ReturnsOk_WhenDeleted()
        {
            SetUserContext(1, "Admin");

            var comment = new Comment { CommentId = 1, UserId = 1 };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);
            _mockCommentRepo.Setup(r => r.DeleteCommentAsync(comment)).ReturnsAsync(true);

            var result = await _controller.DeleteComment(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task DeleteComment_ReturnsBadRequest_WhenDeleteFails()
        {
            SetUserContext(1, "Admin");

            var comment = new Comment { CommentId = 1, UserId = 1 };
            _mockCommentRepo.Setup(r => r.GetCommentByIdAsync(1)).ReturnsAsync(comment);
            _mockCommentRepo.Setup(r => r.DeleteCommentAsync(comment)).ReturnsAsync(false);

            var result = await _controller.DeleteComment(1);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }
    }
}

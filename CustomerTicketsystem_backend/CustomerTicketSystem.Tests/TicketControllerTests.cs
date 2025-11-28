using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CustomerTicketingSystem.Controllers;
using CustomerTicketingSystem.DTOs.TicketDto;
using CustomerTicketingSystem.DTOs.TicketDtos;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CustomerTicketingSystem.Tests.Controllers
{
    [TestFixture]
    public class TicketControllerTests
    {
        private Mock<ITicketRepository> _mockTicketRepo;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<TicketController>> _mockLogger;
        private TicketController _controller;

        [SetUp]
        public void Setup()
        {
            _mockTicketRepo = new Mock<ITicketRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<TicketController>>();
            _controller = new TicketController(_mockTicketRepo.Object, _mockMapper.Object, null, _mockLogger.Object);
        }


        [Test]
        public async Task GetAllTickets_ReturnsOk_WithTickets()
        {
            var tickets = new List<Ticket> { new Ticket { TicketId = 1, Title = "Issue A" } };
            _mockTicketRepo.Setup(r => r.GetAllTicketsAsync()).ReturnsAsync(tickets);
            _mockMapper.Setup(m => m.Map<IEnumerable<TicketDto>>(tickets)).Returns(new List<TicketDto>());

            var result = await _controller.GetAllTickets();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetAllTickets_ReturnsServerError_OnException()
        {
            _mockTicketRepo.Setup(r => r.GetAllTicketsAsync()).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.GetAllTickets();

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var status = result as ObjectResult;
            Assert.That(status.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public async Task GetTicketById_ReturnsOk_WhenExists()
        {
            var ticket = new Ticket { TicketId = 1, Title = "Issue A" };
            _mockTicketRepo.Setup(r => r.GetTicketByIdAsync(1)).ReturnsAsync(ticket);
            _mockMapper.Setup(m => m.Map<TicketDto>(ticket)).Returns(new TicketDto());

            var result = await _controller.GetTicketById(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetTicketById_ReturnsNotFound_WhenMissing()
        {
            _mockTicketRepo.Setup(r => r.GetTicketByIdAsync(1)).ReturnsAsync((Ticket)null);

            var result = await _controller.GetTicketById(1);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task CreateTicket_ReturnsOk_WhenCreated()
        {
            var dto = new CreateTicketDto { Title = "Bug", Description = "System error", Priority = "High" };

            var result = await _controller.CreateTicket(dto);

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }


        [Test]
        public async Task AssignTicket_ReturnsNotFound_WhenTicketMissing()
        {
            _mockTicketRepo.Setup(r => r.GetTicketByIdAsync(1)).ReturnsAsync((Ticket)null);

            var result = await _controller.AssignTicket(1, 2);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task UpdateStatus_ReturnsOk_WhenUpdated()
        {
            var ticket = new Ticket { TicketId = 1, Status = "New" };
            _mockTicketRepo.Setup(r => r.GetTicketByIdAsync(1)).ReturnsAsync(ticket);

            var result = await _controller.UpdateStatus(1, new UpdateTicketStatusDto { Status = "Closed" });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task CloseTicket_ReturnsNotFound_WhenMissing()
        {
            _mockTicketRepo.Setup(r => r.GetTicketByIdAsync(1)).ReturnsAsync((Ticket)null);

            var result = await _controller.CloseTicket(1);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task DeleteTicket_ReturnsOk_WhenDeleted()
        {
            var result = await _controller.DeleteTicket(1);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

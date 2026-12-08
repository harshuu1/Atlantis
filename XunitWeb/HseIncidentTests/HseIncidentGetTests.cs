using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DynamicFormBuilder.Controllers;
using Interface;
using Models;
using Infrastructure;
using Models.Request;
using Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace XunitWeb
{
    public class HseIncidentControllerTests
    {
        private readonly Mock<IHseIncident> _mockRepo;
        private readonly Mock<HseIncidentRule> _mockRule;
        private readonly HseIncidentController _controller;

        public HseIncidentControllerTests()
        {
            _mockRepo = new Mock<IHseIncident>();
            _mockRule = new Mock<HseIncidentRule>();
            _controller = new HseIncidentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HseIncident_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HseIncident> { new HseIncident() };
            _mockRepo.Setup(repo => repo.GetAllHseIncident()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHseIncident(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HseIncident_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHseIncident()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHseIncidentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHseIncident = new HseIncident { ID = testId };
            _mockRepo.Setup(repo => repo.GetHseIncidentById(testId)).ReturnsAsync(expectedHseIncident);

            // Act
            var result = await _controller.GetHseIncidentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHseIncident, okResult.Value);
        }

        [Fact]
        public async Task GetHseIncidentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseIncidentById(testId)).ReturnsAsync((HseIncident)null);

            // Act
            var result = await _controller.GetHseIncidentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HseIncident_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHseIncident = new HseIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHseIncident(newHseIncident)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHseIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HseIncident_NullData_ReturnsBadRequest()
        {
            // Arrange
            HseIncident nullHseIncident = null;

            // Act
            var result = await _controller.Create(nullHseIncident);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HseIncident data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHseIncidentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hseincident = new HseIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseIncidentForm(hseincident)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseIncidentForm(hseincident);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseIncidentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HseIncident nullHseIncident = null;

            // Act
            var result = await _controller.SaveHseIncidentForm(nullHseIncident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHseIncidentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hseincident = new HseIncident();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHseIncidentForm(hseincident)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseIncidentForm(hseincident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

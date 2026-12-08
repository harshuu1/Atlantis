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
    public class JourneyVehicleControllerTests
    {
        private readonly Mock<IJourneyVehicle> _mockRepo;
        private readonly Mock<JourneyVehicleRule> _mockRule;
        private readonly JourneyVehicleController _controller;

        public JourneyVehicleControllerTests()
        {
            _mockRepo = new Mock<IJourneyVehicle>();
            _mockRule = new Mock<JourneyVehicleRule>();
            _controller = new JourneyVehicleController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_JourneyVehicle_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<JourneyVehicle> { new JourneyVehicle() };
            _mockRepo.Setup(repo => repo.GetAllJourneyVehicle()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllJourneyVehicle(), Times.Once);
        }

        [Fact]
        public async Task GetAll_JourneyVehicle_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllJourneyVehicle()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetJourneyVehicleById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedJourneyVehicle = new JourneyVehicle { ID = testId };
            _mockRepo.Setup(repo => repo.GetJourneyVehicleById(testId)).ReturnsAsync(expectedJourneyVehicle);

            // Act
            var result = await _controller.GetJourneyVehicleById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedJourneyVehicle, okResult.Value);
        }

        [Fact]
        public async Task GetJourneyVehicleById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetJourneyVehicleById(testId)).ReturnsAsync((JourneyVehicle)null);

            // Act
            var result = await _controller.GetJourneyVehicleById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_JourneyVehicle_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newJourneyVehicle = new JourneyVehicle();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateJourneyVehicle(newJourneyVehicle)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newJourneyVehicle);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_JourneyVehicle_NullData_ReturnsBadRequest()
        {
            // Arrange
            JourneyVehicle nullJourneyVehicle = null;

            // Act
            var result = await _controller.Create(nullJourneyVehicle);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("JourneyVehicle data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveJourneyVehicleForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var journeyvehicle = new JourneyVehicle();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveJourneyVehicleForm(journeyvehicle)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveJourneyVehicleForm(journeyvehicle);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveJourneyVehicleForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            JourneyVehicle nullJourneyVehicle = null;

            // Act
            var result = await _controller.SaveJourneyVehicleForm(nullJourneyVehicle);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveJourneyVehicleForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var journeyvehicle = new JourneyVehicle();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveJourneyVehicleForm(journeyvehicle)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveJourneyVehicleForm(journeyvehicle);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

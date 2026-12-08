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
    public class HseSafetyAlertControllerTests
    {
        private readonly Mock<IHseSafetyAlert> _mockRepo;
        private readonly Mock<HseSafetyAlertRule> _mockRule;
        private readonly HseSafetyAlertController _controller;

        public HseSafetyAlertControllerTests()
        {
            _mockRepo = new Mock<IHseSafetyAlert>();
            _mockRule = new Mock<HseSafetyAlertRule>();
            _controller = new HseSafetyAlertController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HseSafetyAlert_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HseSafetyAlert> { new HseSafetyAlert() };
            _mockRepo.Setup(repo => repo.GetAllHseSafetyAlert()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHseSafetyAlert(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HseSafetyAlert_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHseSafetyAlert()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHseSafetyAlertById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHseSafetyAlert = new HseSafetyAlert { ID = testId };
            _mockRepo.Setup(repo => repo.GetHseSafetyAlertById(testId)).ReturnsAsync(expectedHseSafetyAlert);

            // Act
            var result = await _controller.GetHseSafetyAlertById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHseSafetyAlert, okResult.Value);
        }

        [Fact]
        public async Task GetHseSafetyAlertById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseSafetyAlertById(testId)).ReturnsAsync((HseSafetyAlert)null);

            // Act
            var result = await _controller.GetHseSafetyAlertById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HseSafetyAlert_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHseSafetyAlert = new HseSafetyAlert();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHseSafetyAlert(newHseSafetyAlert)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHseSafetyAlert);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HseSafetyAlert_NullData_ReturnsBadRequest()
        {
            // Arrange
            HseSafetyAlert nullHseSafetyAlert = null;

            // Act
            var result = await _controller.Create(nullHseSafetyAlert);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HseSafetyAlert data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHseSafetyAlertForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hsesafetyalert = new HseSafetyAlert();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseSafetyAlertForm(hsesafetyalert)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseSafetyAlertForm(hsesafetyalert);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseSafetyAlertForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HseSafetyAlert nullHseSafetyAlert = null;

            // Act
            var result = await _controller.SaveHseSafetyAlertForm(nullHseSafetyAlert);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHseSafetyAlertForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hsesafetyalert = new HseSafetyAlert();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHseSafetyAlertForm(hsesafetyalert)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseSafetyAlertForm(hsesafetyalert);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

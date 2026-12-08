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
    public class SafeTrackObservationControllerTests
    {
        private readonly Mock<ISafeTrackObservation> _mockRepo;
        private readonly Mock<SafeTrackObservationRule> _mockRule;
        private readonly SafeTrackObservationController _controller;

        public SafeTrackObservationControllerTests()
        {
            _mockRepo = new Mock<ISafeTrackObservation>();
            _mockRule = new Mock<SafeTrackObservationRule>();
            _controller = new SafeTrackObservationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_SafeTrackObservation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<SafeTrackObservation> { new SafeTrackObservation() };
            _mockRepo.Setup(repo => repo.GetAllSafeTrackObservation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllSafeTrackObservation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_SafeTrackObservation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllSafeTrackObservation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetSafeTrackObservationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedSafeTrackObservation = new SafeTrackObservation { ID = testId };
            _mockRepo.Setup(repo => repo.GetSafeTrackObservationById(testId)).ReturnsAsync(expectedSafeTrackObservation);

            // Act
            var result = await _controller.GetSafeTrackObservationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedSafeTrackObservation, okResult.Value);
        }

        [Fact]
        public async Task GetSafeTrackObservationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSafeTrackObservationById(testId)).ReturnsAsync((SafeTrackObservation)null);

            // Act
            var result = await _controller.GetSafeTrackObservationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_SafeTrackObservation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newSafeTrackObservation = new SafeTrackObservation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateSafeTrackObservation(newSafeTrackObservation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newSafeTrackObservation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_SafeTrackObservation_NullData_ReturnsBadRequest()
        {
            // Arrange
            SafeTrackObservation nullSafeTrackObservation = null;

            // Act
            var result = await _controller.Create(nullSafeTrackObservation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("SafeTrackObservation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveSafeTrackObservationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var safetrackobservation = new SafeTrackObservation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSafeTrackObservationForm(safetrackobservation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSafeTrackObservationForm(safetrackobservation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSafeTrackObservationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            SafeTrackObservation nullSafeTrackObservation = null;

            // Act
            var result = await _controller.SaveSafeTrackObservationForm(nullSafeTrackObservation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveSafeTrackObservationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var safetrackobservation = new SafeTrackObservation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveSafeTrackObservationForm(safetrackobservation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSafeTrackObservationForm(safetrackobservation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

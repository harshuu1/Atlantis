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
    public class TrainingSessionControllerTests
    {
        private readonly Mock<ITrainingSession> _mockRepo;
        private readonly Mock<TrainingSessionRule> _mockRule;
        private readonly TrainingSessionController _controller;

        public TrainingSessionControllerTests()
        {
            _mockRepo = new Mock<ITrainingSession>();
            _mockRule = new Mock<TrainingSessionRule>();
            _controller = new TrainingSessionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TrainingSession_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TrainingSession> { new TrainingSession() };
            _mockRepo.Setup(repo => repo.GetAllTrainingSession()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTrainingSession(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TrainingSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTrainingSession()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTrainingSessionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTrainingSession = new TrainingSession { ID = testId };
            _mockRepo.Setup(repo => repo.GetTrainingSessionById(testId)).ReturnsAsync(expectedTrainingSession);

            // Act
            var result = await _controller.GetTrainingSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTrainingSession, okResult.Value);
        }

        [Fact]
        public async Task GetTrainingSessionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingSessionById(testId)).ReturnsAsync((TrainingSession)null);

            // Act
            var result = await _controller.GetTrainingSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TrainingSession_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTrainingSession = new TrainingSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTrainingSession(newTrainingSession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTrainingSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TrainingSession_NullData_ReturnsBadRequest()
        {
            // Arrange
            TrainingSession nullTrainingSession = null;

            // Act
            var result = await _controller.Create(nullTrainingSession);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TrainingSession data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTrainingSessionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var trainingsession = new TrainingSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingSessionForm(trainingsession)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingSessionForm(trainingsession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingSessionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TrainingSession nullTrainingSession = null;

            // Act
            var result = await _controller.SaveTrainingSessionForm(nullTrainingSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTrainingSessionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var trainingsession = new TrainingSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingSessionForm(trainingsession)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingSessionForm(trainingsession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

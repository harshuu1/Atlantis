using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using DynamicFormBuilder.Controllers;
using Interface;
using Models;
using Models.Request;
using Models.Response;
using Infrastructure;

namespace XunitWeb
{
    public class TrainingSessionPostTests
    {
        private readonly Mock<ITrainingSession> _mockRepo;
        private readonly Mock<TrainingSessionRule> _mockRule;
        private readonly TrainingSessionController _controller;

        public TrainingSessionPostTests()
        {
            _mockRepo = new Mock<ITrainingSession>();
            _mockRule = new Mock<TrainingSessionRule>();
            _controller = new TrainingSessionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TrainingSession_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TrainingSession> { new TrainingSession() };
            _mockRepo.Setup(repo => repo.GetAllTrainingSession()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TrainingSession>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTrainingSessionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTrainingSession = new TrainingSession();
            _mockRepo.Setup(repo => repo.GetTrainingSessionById(testId)).ReturnsAsync(testTrainingSession);

            // Act
            var result = await _controller.GetTrainingSessionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TrainingSession>(okResult.Value);
        }

        [Fact]
        public async Task GetTrainingSessionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingSessionById(testId)).ReturnsAsync((TrainingSession)null);

            // Act
            var result = await _controller.GetTrainingSessionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TrainingSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingSession = new TrainingSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTrainingSession(It.IsAny<TrainingSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTrainingSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TrainingSession_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTrainingSession_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingSession = new TrainingSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTrainingSession(It.IsAny<TrainingSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTrainingSession(testTrainingSession);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTrainingSession_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTrainingSession = new TrainingSession();
            _mockRepo.Setup(repo => repo.UpdateTrainingSession(It.IsAny<TrainingSession>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTrainingSession(testTrainingSession);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTrainingSessionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTrainingSession = new TrainingSession();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingSessionForm(It.IsAny<TrainingSession>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingSessionForm(testTrainingSession);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingSessionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTrainingSessionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTrainingSessionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTrainingSession = new TrainingSession();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingSessionForm(It.IsAny<TrainingSession>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingSessionForm(testTrainingSession);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

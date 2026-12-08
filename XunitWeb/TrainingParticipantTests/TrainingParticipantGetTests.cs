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
    public class TrainingParticipantControllerTests
    {
        private readonly Mock<ITrainingParticipant> _mockRepo;
        private readonly Mock<TrainingParticipantRule> _mockRule;
        private readonly TrainingParticipantController _controller;

        public TrainingParticipantControllerTests()
        {
            _mockRepo = new Mock<ITrainingParticipant>();
            _mockRule = new Mock<TrainingParticipantRule>();
            _controller = new TrainingParticipantController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TrainingParticipant_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TrainingParticipant> { new TrainingParticipant() };
            _mockRepo.Setup(repo => repo.GetAllTrainingParticipant()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTrainingParticipant(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TrainingParticipant_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTrainingParticipant()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTrainingParticipantById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTrainingParticipant = new TrainingParticipant { ID = testId };
            _mockRepo.Setup(repo => repo.GetTrainingParticipantById(testId)).ReturnsAsync(expectedTrainingParticipant);

            // Act
            var result = await _controller.GetTrainingParticipantById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTrainingParticipant, okResult.Value);
        }

        [Fact]
        public async Task GetTrainingParticipantById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingParticipantById(testId)).ReturnsAsync((TrainingParticipant)null);

            // Act
            var result = await _controller.GetTrainingParticipantById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetTrainingParticipantByTrainingSessionId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<TrainingParticipant> { new TrainingParticipant() };
            var pagedResult = new PagedResult<TrainingParticipant> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetTrainingParticipantByTrainingSessionId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetTrainingParticipantByTrainingSessionId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<TrainingParticipant>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetTrainingParticipantByTrainingSessionId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetTrainingParticipantByTrainingSessionId(testId, skip, take)).ReturnsAsync((PagedResult<TrainingParticipant>)null);

            // Act
            var result = await _controller.GetTrainingParticipantByTrainingSessionId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TrainingParticipant_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTrainingParticipant = new TrainingParticipant();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTrainingParticipant(newTrainingParticipant)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTrainingParticipant);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TrainingParticipant_NullData_ReturnsBadRequest()
        {
            // Arrange
            TrainingParticipant nullTrainingParticipant = null;

            // Act
            var result = await _controller.Create(nullTrainingParticipant);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TrainingParticipant data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTrainingParticipantForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var trainingparticipant = new TrainingParticipant();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingParticipantForm(trainingparticipant)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingParticipantForm(trainingparticipant);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingParticipantForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TrainingParticipant nullTrainingParticipant = null;

            // Act
            var result = await _controller.SaveTrainingParticipantForm(nullTrainingParticipant);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTrainingParticipantForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var trainingparticipant = new TrainingParticipant();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingParticipantForm(trainingparticipant)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingParticipantForm(trainingparticipant);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

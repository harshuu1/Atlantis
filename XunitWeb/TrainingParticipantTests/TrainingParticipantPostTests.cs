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
    public class TrainingParticipantPostTests
    {
        private readonly Mock<ITrainingParticipant> _mockRepo;
        private readonly Mock<TrainingParticipantRule> _mockRule;
        private readonly TrainingParticipantController _controller;

        public TrainingParticipantPostTests()
        {
            _mockRepo = new Mock<ITrainingParticipant>();
            _mockRule = new Mock<TrainingParticipantRule>();
            _controller = new TrainingParticipantController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TrainingParticipant_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TrainingParticipant> { new TrainingParticipant() };
            _mockRepo.Setup(repo => repo.GetAllTrainingParticipant()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TrainingParticipant>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTrainingParticipantById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTrainingParticipant = new TrainingParticipant();
            _mockRepo.Setup(repo => repo.GetTrainingParticipantById(testId)).ReturnsAsync(testTrainingParticipant);

            // Act
            var result = await _controller.GetTrainingParticipantById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TrainingParticipant>(okResult.Value);
        }

        [Fact]
        public async Task GetTrainingParticipantById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingParticipantById(testId)).ReturnsAsync((TrainingParticipant)null);

            // Act
            var result = await _controller.GetTrainingParticipantById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetTrainingParticipantByTrainingSessionId Tests

        [Fact]
        public async Task GetTrainingParticipantByTrainingSessionId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<TrainingParticipant> { new TrainingParticipant() };
            var pagedResult = new PagedResult<TrainingParticipant> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetTrainingParticipantByTrainingSessionId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetTrainingParticipantByTrainingSessionId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<TrainingParticipant>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<TrainingParticipant>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetTrainingParticipantByTrainingSessionId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TrainingParticipant_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingParticipant = new TrainingParticipant();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTrainingParticipant(It.IsAny<TrainingParticipant>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTrainingParticipant);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TrainingParticipant_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTrainingParticipant_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingParticipant = new TrainingParticipant();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTrainingParticipant(It.IsAny<TrainingParticipant>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTrainingParticipant(testTrainingParticipant);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTrainingParticipant_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTrainingParticipant = new TrainingParticipant();
            _mockRepo.Setup(repo => repo.UpdateTrainingParticipant(It.IsAny<TrainingParticipant>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTrainingParticipant(testTrainingParticipant);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTrainingParticipantForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTrainingParticipant = new TrainingParticipant();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingParticipantForm(It.IsAny<TrainingParticipant>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingParticipantForm(testTrainingParticipant);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingParticipantForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTrainingParticipantForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTrainingParticipantForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTrainingParticipant = new TrainingParticipant();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingParticipantForm(It.IsAny<TrainingParticipant>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingParticipantForm(testTrainingParticipant);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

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
    public class FitToWorkRecordControllerTests
    {
        private readonly Mock<IFitToWorkRecord> _mockRepo;
        private readonly Mock<FitToWorkRecordRule> _mockRule;
        private readonly FitToWorkRecordController _controller;

        public FitToWorkRecordControllerTests()
        {
            _mockRepo = new Mock<IFitToWorkRecord>();
            _mockRule = new Mock<FitToWorkRecordRule>();
            _controller = new FitToWorkRecordController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FitToWorkRecord_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FitToWorkRecord> { new FitToWorkRecord() };
            _mockRepo.Setup(repo => repo.GetAllFitToWorkRecord()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFitToWorkRecord(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FitToWorkRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFitToWorkRecord()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFitToWorkRecordById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFitToWorkRecord = new FitToWorkRecord { ID = testId };
            _mockRepo.Setup(repo => repo.GetFitToWorkRecordById(testId)).ReturnsAsync(expectedFitToWorkRecord);

            // Act
            var result = await _controller.GetFitToWorkRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFitToWorkRecord, okResult.Value);
        }

        [Fact]
        public async Task GetFitToWorkRecordById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFitToWorkRecordById(testId)).ReturnsAsync((FitToWorkRecord)null);

            // Act
            var result = await _controller.GetFitToWorkRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FitToWorkRecord_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFitToWorkRecord = new FitToWorkRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFitToWorkRecord(newFitToWorkRecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFitToWorkRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FitToWorkRecord_NullData_ReturnsBadRequest()
        {
            // Arrange
            FitToWorkRecord nullFitToWorkRecord = null;

            // Act
            var result = await _controller.Create(nullFitToWorkRecord);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FitToWorkRecord data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFitToWorkRecordForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var fittoworkrecord = new FitToWorkRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFitToWorkRecordForm(fittoworkrecord)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFitToWorkRecordForm(fittoworkrecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFitToWorkRecordForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FitToWorkRecord nullFitToWorkRecord = null;

            // Act
            var result = await _controller.SaveFitToWorkRecordForm(nullFitToWorkRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFitToWorkRecordForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var fittoworkrecord = new FitToWorkRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFitToWorkRecordForm(fittoworkrecord)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFitToWorkRecordForm(fittoworkrecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

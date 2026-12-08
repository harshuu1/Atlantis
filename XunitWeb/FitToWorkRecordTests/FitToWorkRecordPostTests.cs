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
    public class FitToWorkRecordPostTests
    {
        private readonly Mock<IFitToWorkRecord> _mockRepo;
        private readonly Mock<FitToWorkRecordRule> _mockRule;
        private readonly FitToWorkRecordController _controller;

        public FitToWorkRecordPostTests()
        {
            _mockRepo = new Mock<IFitToWorkRecord>();
            _mockRule = new Mock<FitToWorkRecordRule>();
            _controller = new FitToWorkRecordController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FitToWorkRecord_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FitToWorkRecord> { new FitToWorkRecord() };
            _mockRepo.Setup(repo => repo.GetAllFitToWorkRecord()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FitToWorkRecord>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFitToWorkRecordById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFitToWorkRecord = new FitToWorkRecord();
            _mockRepo.Setup(repo => repo.GetFitToWorkRecordById(testId)).ReturnsAsync(testFitToWorkRecord);

            // Act
            var result = await _controller.GetFitToWorkRecordById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FitToWorkRecord>(okResult.Value);
        }

        [Fact]
        public async Task GetFitToWorkRecordById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFitToWorkRecordById(testId)).ReturnsAsync((FitToWorkRecord)null);

            // Act
            var result = await _controller.GetFitToWorkRecordById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FitToWorkRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFitToWorkRecord = new FitToWorkRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFitToWorkRecord(It.IsAny<FitToWorkRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFitToWorkRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FitToWorkRecord_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFitToWorkRecord_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFitToWorkRecord = new FitToWorkRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFitToWorkRecord(It.IsAny<FitToWorkRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFitToWorkRecord(testFitToWorkRecord);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFitToWorkRecord_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFitToWorkRecord = new FitToWorkRecord();
            _mockRepo.Setup(repo => repo.UpdateFitToWorkRecord(It.IsAny<FitToWorkRecord>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFitToWorkRecord(testFitToWorkRecord);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFitToWorkRecordForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFitToWorkRecord = new FitToWorkRecord();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFitToWorkRecordForm(It.IsAny<FitToWorkRecord>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFitToWorkRecordForm(testFitToWorkRecord);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFitToWorkRecordForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFitToWorkRecordForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFitToWorkRecordForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFitToWorkRecord = new FitToWorkRecord();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFitToWorkRecordForm(It.IsAny<FitToWorkRecord>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFitToWorkRecordForm(testFitToWorkRecord);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

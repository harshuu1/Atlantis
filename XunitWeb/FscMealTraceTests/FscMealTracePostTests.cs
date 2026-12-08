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
    public class FscMealTracePostTests
    {
        private readonly Mock<IFscMealTrace> _mockRepo;
        private readonly Mock<FscMealTraceRule> _mockRule;
        private readonly FscMealTraceController _controller;

        public FscMealTracePostTests()
        {
            _mockRepo = new Mock<IFscMealTrace>();
            _mockRule = new Mock<FscMealTraceRule>();
            _controller = new FscMealTraceController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FscMealTrace_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FscMealTrace> { new FscMealTrace() };
            _mockRepo.Setup(repo => repo.GetAllFscMealTrace()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FscMealTrace>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFscMealTraceById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFscMealTrace = new FscMealTrace();
            _mockRepo.Setup(repo => repo.GetFscMealTraceById(testId)).ReturnsAsync(testFscMealTrace);

            // Act
            var result = await _controller.GetFscMealTraceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FscMealTrace>(okResult.Value);
        }

        [Fact]
        public async Task GetFscMealTraceById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFscMealTraceById(testId)).ReturnsAsync((FscMealTrace)null);

            // Act
            var result = await _controller.GetFscMealTraceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetFscMealTraceByFoodSafetyIncidentId Tests

        [Fact]
        public async Task GetFscMealTraceByFoodSafetyIncidentId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<FscMealTrace> { new FscMealTrace() };
            var pagedResult = new PagedResult<FscMealTrace> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<FscMealTrace>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<FscMealTrace>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetFscMealTraceByFoodSafetyIncidentId_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take)).ReturnsAsync((PagedResult<FscMealTrace>)null);

            // Act
            var result = await _controller.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FscMealTrace_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFscMealTrace = new FscMealTrace();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFscMealTrace(It.IsAny<FscMealTrace>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFscMealTrace);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FscMealTrace_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFscMealTrace_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFscMealTrace = new FscMealTrace();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFscMealTrace(It.IsAny<FscMealTrace>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFscMealTrace(testFscMealTrace);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFscMealTrace_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFscMealTrace = new FscMealTrace();
            _mockRepo.Setup(repo => repo.UpdateFscMealTrace(It.IsAny<FscMealTrace>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFscMealTrace(testFscMealTrace);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFscMealTraceForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFscMealTrace = new FscMealTrace();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFscMealTraceForm(It.IsAny<FscMealTrace>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFscMealTraceForm(testFscMealTrace);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFscMealTraceForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFscMealTraceForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFscMealTraceForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFscMealTrace = new FscMealTrace();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFscMealTraceForm(It.IsAny<FscMealTrace>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFscMealTraceForm(testFscMealTrace);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

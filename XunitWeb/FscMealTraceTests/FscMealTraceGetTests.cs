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
    public class FscMealTraceControllerTests
    {
        private readonly Mock<IFscMealTrace> _mockRepo;
        private readonly Mock<FscMealTraceRule> _mockRule;
        private readonly FscMealTraceController _controller;

        public FscMealTraceControllerTests()
        {
            _mockRepo = new Mock<IFscMealTrace>();
            _mockRule = new Mock<FscMealTraceRule>();
            _controller = new FscMealTraceController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FscMealTrace_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FscMealTrace> { new FscMealTrace() };
            _mockRepo.Setup(repo => repo.GetAllFscMealTrace()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFscMealTrace(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FscMealTrace_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFscMealTrace()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFscMealTraceById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFscMealTrace = new FscMealTrace { ID = testId };
            _mockRepo.Setup(repo => repo.GetFscMealTraceById(testId)).ReturnsAsync(expectedFscMealTrace);

            // Act
            var result = await _controller.GetFscMealTraceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFscMealTrace, okResult.Value);
        }

        [Fact]
        public async Task GetFscMealTraceById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFscMealTraceById(testId)).ReturnsAsync((FscMealTrace)null);

            // Act
            var result = await _controller.GetFscMealTraceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetFscMealTraceByFoodSafetyIncidentId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<FscMealTrace> { new FscMealTrace() };
            var pagedResult = new PagedResult<FscMealTrace> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetFscMealTraceByFoodSafetyIncidentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<FscMealTrace>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetFscMealTraceByFoodSafetyIncidentId_InvalidId_ReturnsNotFound()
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

        [Fact]
        public async Task Create_FscMealTrace_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFscMealTrace = new FscMealTrace();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFscMealTrace(newFscMealTrace)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFscMealTrace);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FscMealTrace_NullData_ReturnsBadRequest()
        {
            // Arrange
            FscMealTrace nullFscMealTrace = null;

            // Act
            var result = await _controller.Create(nullFscMealTrace);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FscMealTrace data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFscMealTraceForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var fscmealtrace = new FscMealTrace();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFscMealTraceForm(fscmealtrace)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFscMealTraceForm(fscmealtrace);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFscMealTraceForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FscMealTrace nullFscMealTrace = null;

            // Act
            var result = await _controller.SaveFscMealTraceForm(nullFscMealTrace);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFscMealTraceForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var fscmealtrace = new FscMealTrace();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFscMealTraceForm(fscmealtrace)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFscMealTraceForm(fscmealtrace);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

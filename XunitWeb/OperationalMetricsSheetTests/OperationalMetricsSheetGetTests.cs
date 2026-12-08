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
    public class OperationalMetricsSheetControllerTests
    {
        private readonly Mock<IOperationalMetricsSheet> _mockRepo;
        private readonly Mock<OperationalMetricsSheetRule> _mockRule;
        private readonly OperationalMetricsSheetController _controller;

        public OperationalMetricsSheetControllerTests()
        {
            _mockRepo = new Mock<IOperationalMetricsSheet>();
            _mockRule = new Mock<OperationalMetricsSheetRule>();
            _controller = new OperationalMetricsSheetController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_OperationalMetricsSheet_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<OperationalMetricsSheet> { new OperationalMetricsSheet() };
            _mockRepo.Setup(repo => repo.GetAllOperationalMetricsSheet()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllOperationalMetricsSheet(), Times.Once);
        }

        [Fact]
        public async Task GetAll_OperationalMetricsSheet_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllOperationalMetricsSheet()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetOperationalMetricsSheetById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedOperationalMetricsSheet = new OperationalMetricsSheet { ID = testId };
            _mockRepo.Setup(repo => repo.GetOperationalMetricsSheetById(testId)).ReturnsAsync(expectedOperationalMetricsSheet);

            // Act
            var result = await _controller.GetOperationalMetricsSheetById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedOperationalMetricsSheet, okResult.Value);
        }

        [Fact]
        public async Task GetOperationalMetricsSheetById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetOperationalMetricsSheetById(testId)).ReturnsAsync((OperationalMetricsSheet)null);

            // Act
            var result = await _controller.GetOperationalMetricsSheetById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_OperationalMetricsSheet_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newOperationalMetricsSheet = new OperationalMetricsSheet();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateOperationalMetricsSheet(newOperationalMetricsSheet)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newOperationalMetricsSheet);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_OperationalMetricsSheet_NullData_ReturnsBadRequest()
        {
            // Arrange
            OperationalMetricsSheet nullOperationalMetricsSheet = null;

            // Act
            var result = await _controller.Create(nullOperationalMetricsSheet);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("OperationalMetricsSheet data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var operationalmetricssheet = new OperationalMetricsSheet();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveOperationalMetricsSheetForm(operationalmetricssheet)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(operationalmetricssheet);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            OperationalMetricsSheet nullOperationalMetricsSheet = null;

            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(nullOperationalMetricsSheet);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var operationalmetricssheet = new OperationalMetricsSheet();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveOperationalMetricsSheetForm(operationalmetricssheet)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(operationalmetricssheet);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

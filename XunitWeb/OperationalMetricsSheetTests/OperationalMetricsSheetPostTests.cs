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
    public class OperationalMetricsSheetPostTests
    {
        private readonly Mock<IOperationalMetricsSheet> _mockRepo;
        private readonly Mock<OperationalMetricsSheetRule> _mockRule;
        private readonly OperationalMetricsSheetController _controller;

        public OperationalMetricsSheetPostTests()
        {
            _mockRepo = new Mock<IOperationalMetricsSheet>();
            _mockRule = new Mock<OperationalMetricsSheetRule>();
            _controller = new OperationalMetricsSheetController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_OperationalMetricsSheet_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<OperationalMetricsSheet> { new OperationalMetricsSheet() };
            _mockRepo.Setup(repo => repo.GetAllOperationalMetricsSheet()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<OperationalMetricsSheet>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetOperationalMetricsSheetById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            _mockRepo.Setup(repo => repo.GetOperationalMetricsSheetById(testId)).ReturnsAsync(testOperationalMetricsSheet);

            // Act
            var result = await _controller.GetOperationalMetricsSheetById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<OperationalMetricsSheet>(okResult.Value);
        }

        [Fact]
        public async Task GetOperationalMetricsSheetById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetOperationalMetricsSheetById(testId)).ReturnsAsync((OperationalMetricsSheet)null);

            // Act
            var result = await _controller.GetOperationalMetricsSheetById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_OperationalMetricsSheet_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateOperationalMetricsSheet(It.IsAny<OperationalMetricsSheet>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testOperationalMetricsSheet);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_OperationalMetricsSheet_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateOperationalMetricsSheet_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateOperationalMetricsSheet(It.IsAny<OperationalMetricsSheet>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateOperationalMetricsSheet(testOperationalMetricsSheet);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateOperationalMetricsSheet_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            _mockRepo.Setup(repo => repo.UpdateOperationalMetricsSheet(It.IsAny<OperationalMetricsSheet>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateOperationalMetricsSheet(testOperationalMetricsSheet);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveOperationalMetricsSheetForm(It.IsAny<OperationalMetricsSheet>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(testOperationalMetricsSheet);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveOperationalMetricsSheetForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testOperationalMetricsSheet = new OperationalMetricsSheet();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveOperationalMetricsSheetForm(It.IsAny<OperationalMetricsSheet>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveOperationalMetricsSheetForm(testOperationalMetricsSheet);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

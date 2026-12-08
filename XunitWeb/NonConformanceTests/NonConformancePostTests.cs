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
    public class NonConformancePostTests
    {
        private readonly Mock<INonConformance> _mockRepo;
        private readonly Mock<NonConformanceRule> _mockRule;
        private readonly NonConformanceController _controller;

        public NonConformancePostTests()
        {
            _mockRepo = new Mock<INonConformance>();
            _mockRule = new Mock<NonConformanceRule>();
            _controller = new NonConformanceController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_NonConformance_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<NonConformance> { new NonConformance() };
            _mockRepo.Setup(repo => repo.GetAllNonConformance()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<NonConformance>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetNonConformanceById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testNonConformance = new NonConformance();
            _mockRepo.Setup(repo => repo.GetNonConformanceById(testId)).ReturnsAsync(testNonConformance);

            // Act
            var result = await _controller.GetNonConformanceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<NonConformance>(okResult.Value);
        }

        [Fact]
        public async Task GetNonConformanceById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetNonConformanceById(testId)).ReturnsAsync((NonConformance)null);

            // Act
            var result = await _controller.GetNonConformanceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_NonConformance_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testNonConformance = new NonConformance();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateNonConformance(It.IsAny<NonConformance>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testNonConformance);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_NonConformance_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateNonConformance_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testNonConformance = new NonConformance();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateNonConformance(It.IsAny<NonConformance>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateNonConformance(testNonConformance);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateNonConformance_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testNonConformance = new NonConformance();
            _mockRepo.Setup(repo => repo.UpdateNonConformance(It.IsAny<NonConformance>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateNonConformance(testNonConformance);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveNonConformanceForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testNonConformance = new NonConformance();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveNonConformanceForm(It.IsAny<NonConformance>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveNonConformanceForm(testNonConformance);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveNonConformanceForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveNonConformanceForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveNonConformanceForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testNonConformance = new NonConformance();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveNonConformanceForm(It.IsAny<NonConformance>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveNonConformanceForm(testNonConformance);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

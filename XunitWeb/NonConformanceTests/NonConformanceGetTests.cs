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
    public class NonConformanceControllerTests
    {
        private readonly Mock<INonConformance> _mockRepo;
        private readonly Mock<NonConformanceRule> _mockRule;
        private readonly NonConformanceController _controller;

        public NonConformanceControllerTests()
        {
            _mockRepo = new Mock<INonConformance>();
            _mockRule = new Mock<NonConformanceRule>();
            _controller = new NonConformanceController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_NonConformance_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<NonConformance> { new NonConformance() };
            _mockRepo.Setup(repo => repo.GetAllNonConformance()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllNonConformance(), Times.Once);
        }

        [Fact]
        public async Task GetAll_NonConformance_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllNonConformance()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetNonConformanceById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedNonConformance = new NonConformance { ID = testId };
            _mockRepo.Setup(repo => repo.GetNonConformanceById(testId)).ReturnsAsync(expectedNonConformance);

            // Act
            var result = await _controller.GetNonConformanceById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedNonConformance, okResult.Value);
        }

        [Fact]
        public async Task GetNonConformanceById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetNonConformanceById(testId)).ReturnsAsync((NonConformance)null);

            // Act
            var result = await _controller.GetNonConformanceById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_NonConformance_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newNonConformance = new NonConformance();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateNonConformance(newNonConformance)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newNonConformance);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_NonConformance_NullData_ReturnsBadRequest()
        {
            // Arrange
            NonConformance nullNonConformance = null;

            // Act
            var result = await _controller.Create(nullNonConformance);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("NonConformance data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveNonConformanceForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var nonconformance = new NonConformance();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveNonConformanceForm(nonconformance)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveNonConformanceForm(nonconformance);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveNonConformanceForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            NonConformance nullNonConformance = null;

            // Act
            var result = await _controller.SaveNonConformanceForm(nullNonConformance);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveNonConformanceForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var nonconformance = new NonConformance();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveNonConformanceForm(nonconformance)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveNonConformanceForm(nonconformance);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

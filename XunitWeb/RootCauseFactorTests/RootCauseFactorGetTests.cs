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
    public class RootCauseFactorControllerTests
    {
        private readonly Mock<IRootCauseFactor> _mockRepo;
        private readonly Mock<RootCauseFactorRule> _mockRule;
        private readonly RootCauseFactorController _controller;

        public RootCauseFactorControllerTests()
        {
            _mockRepo = new Mock<IRootCauseFactor>();
            _mockRule = new Mock<RootCauseFactorRule>();
            _controller = new RootCauseFactorController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_RootCauseFactor_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<RootCauseFactor> { new RootCauseFactor() };
            _mockRepo.Setup(repo => repo.GetAllRootCauseFactor()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllRootCauseFactor(), Times.Once);
        }

        [Fact]
        public async Task GetAll_RootCauseFactor_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllRootCauseFactor()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetRootCauseFactorById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedRootCauseFactor = new RootCauseFactor { ID = testId };
            _mockRepo.Setup(repo => repo.GetRootCauseFactorById(testId)).ReturnsAsync(expectedRootCauseFactor);

            // Act
            var result = await _controller.GetRootCauseFactorById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedRootCauseFactor, okResult.Value);
        }

        [Fact]
        public async Task GetRootCauseFactorById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRootCauseFactorById(testId)).ReturnsAsync((RootCauseFactor)null);

            // Act
            var result = await _controller.GetRootCauseFactorById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_RootCauseFactor_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newRootCauseFactor = new RootCauseFactor();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateRootCauseFactor(newRootCauseFactor)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newRootCauseFactor);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_RootCauseFactor_NullData_ReturnsBadRequest()
        {
            // Arrange
            RootCauseFactor nullRootCauseFactor = null;

            // Act
            var result = await _controller.Create(nullRootCauseFactor);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("RootCauseFactor data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveRootCauseFactorForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var rootcausefactor = new RootCauseFactor();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRootCauseFactorForm(rootcausefactor)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRootCauseFactorForm(rootcausefactor);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRootCauseFactorForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            RootCauseFactor nullRootCauseFactor = null;

            // Act
            var result = await _controller.SaveRootCauseFactorForm(nullRootCauseFactor);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveRootCauseFactorForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var rootcausefactor = new RootCauseFactor();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveRootCauseFactorForm(rootcausefactor)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRootCauseFactorForm(rootcausefactor);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

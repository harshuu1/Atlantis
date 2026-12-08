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
    public class HseInvestigationControllerTests
    {
        private readonly Mock<IHseInvestigation> _mockRepo;
        private readonly Mock<HseInvestigationRule> _mockRule;
        private readonly HseInvestigationController _controller;

        public HseInvestigationControllerTests()
        {
            _mockRepo = new Mock<IHseInvestigation>();
            _mockRule = new Mock<HseInvestigationRule>();
            _controller = new HseInvestigationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HseInvestigation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HseInvestigation> { new HseInvestigation() };
            _mockRepo.Setup(repo => repo.GetAllHseInvestigation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHseInvestigation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HseInvestigation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHseInvestigation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHseInvestigationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHseInvestigation = new HseInvestigation { ID = testId };
            _mockRepo.Setup(repo => repo.GetHseInvestigationById(testId)).ReturnsAsync(expectedHseInvestigation);

            // Act
            var result = await _controller.GetHseInvestigationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHseInvestigation, okResult.Value);
        }

        [Fact]
        public async Task GetHseInvestigationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseInvestigationById(testId)).ReturnsAsync((HseInvestigation)null);

            // Act
            var result = await _controller.GetHseInvestigationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HseInvestigation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHseInvestigation = new HseInvestigation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHseInvestigation(newHseInvestigation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHseInvestigation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HseInvestigation_NullData_ReturnsBadRequest()
        {
            // Arrange
            HseInvestigation nullHseInvestigation = null;

            // Act
            var result = await _controller.Create(nullHseInvestigation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HseInvestigation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHseInvestigationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hseinvestigation = new HseInvestigation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseInvestigationForm(hseinvestigation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseInvestigationForm(hseinvestigation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseInvestigationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HseInvestigation nullHseInvestigation = null;

            // Act
            var result = await _controller.SaveHseInvestigationForm(nullHseInvestigation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHseInvestigationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hseinvestigation = new HseInvestigation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHseInvestigationForm(hseinvestigation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseInvestigationForm(hseinvestigation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

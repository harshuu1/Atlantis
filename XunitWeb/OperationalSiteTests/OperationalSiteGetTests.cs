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
    public class OperationalSiteControllerTests
    {
        private readonly Mock<IOperationalSite> _mockRepo;
        private readonly Mock<OperationalSiteRule> _mockRule;
        private readonly OperationalSiteController _controller;

        public OperationalSiteControllerTests()
        {
            _mockRepo = new Mock<IOperationalSite>();
            _mockRule = new Mock<OperationalSiteRule>();
            _controller = new OperationalSiteController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_OperationalSite_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<OperationalSite> { new OperationalSite() };
            _mockRepo.Setup(repo => repo.GetAllOperationalSite()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllOperationalSite(), Times.Once);
        }

        [Fact]
        public async Task GetAll_OperationalSite_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllOperationalSite()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetOperationalSiteById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedOperationalSite = new OperationalSite { ID = testId };
            _mockRepo.Setup(repo => repo.GetOperationalSiteById(testId)).ReturnsAsync(expectedOperationalSite);

            // Act
            var result = await _controller.GetOperationalSiteById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedOperationalSite, okResult.Value);
        }

        [Fact]
        public async Task GetOperationalSiteById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetOperationalSiteById(testId)).ReturnsAsync((OperationalSite)null);

            // Act
            var result = await _controller.GetOperationalSiteById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_OperationalSite_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newOperationalSite = new OperationalSite();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateOperationalSite(newOperationalSite)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newOperationalSite);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_OperationalSite_NullData_ReturnsBadRequest()
        {
            // Arrange
            OperationalSite nullOperationalSite = null;

            // Act
            var result = await _controller.Create(nullOperationalSite);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("OperationalSite data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveOperationalSiteForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var operationalsite = new OperationalSite();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveOperationalSiteForm(operationalsite)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveOperationalSiteForm(operationalsite);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveOperationalSiteForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            OperationalSite nullOperationalSite = null;

            // Act
            var result = await _controller.SaveOperationalSiteForm(nullOperationalSite);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveOperationalSiteForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var operationalsite = new OperationalSite();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveOperationalSiteForm(operationalsite)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveOperationalSiteForm(operationalsite);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class IncidentCategoryControllerTests
    {
        private readonly Mock<IIncidentCategory> _mockRepo;
        private readonly Mock<IncidentCategoryRule> _mockRule;
        private readonly IncidentCategoryController _controller;

        public IncidentCategoryControllerTests()
        {
            _mockRepo = new Mock<IIncidentCategory>();
            _mockRule = new Mock<IncidentCategoryRule>();
            _controller = new IncidentCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_IncidentCategory_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<IncidentCategory> { new IncidentCategory() };
            _mockRepo.Setup(repo => repo.GetAllIncidentCategory()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllIncidentCategory(), Times.Once);
        }

        [Fact]
        public async Task GetAll_IncidentCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllIncidentCategory()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetIncidentCategoryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedIncidentCategory = new IncidentCategory { ID = testId };
            _mockRepo.Setup(repo => repo.GetIncidentCategoryById(testId)).ReturnsAsync(expectedIncidentCategory);

            // Act
            var result = await _controller.GetIncidentCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedIncidentCategory, okResult.Value);
        }

        [Fact]
        public async Task GetIncidentCategoryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIncidentCategoryById(testId)).ReturnsAsync((IncidentCategory)null);

            // Act
            var result = await _controller.GetIncidentCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_IncidentCategory_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newIncidentCategory = new IncidentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateIncidentCategory(newIncidentCategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newIncidentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_IncidentCategory_NullData_ReturnsBadRequest()
        {
            // Arrange
            IncidentCategory nullIncidentCategory = null;

            // Act
            var result = await _controller.Create(nullIncidentCategory);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("IncidentCategory data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var incidentcategory = new IncidentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(incidentcategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIncidentCategoryForm(incidentcategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            IncidentCategory nullIncidentCategory = null;

            // Act
            var result = await _controller.SaveIncidentCategoryForm(nullIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var incidentcategory = new IncidentCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(incidentcategory)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIncidentCategoryForm(incidentcategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class ObservationCategoryControllerTests
    {
        private readonly Mock<IObservationCategory> _mockRepo;
        private readonly Mock<ObservationCategoryRule> _mockRule;
        private readonly ObservationCategoryController _controller;

        public ObservationCategoryControllerTests()
        {
            _mockRepo = new Mock<IObservationCategory>();
            _mockRule = new Mock<ObservationCategoryRule>();
            _controller = new ObservationCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ObservationCategory_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ObservationCategory> { new ObservationCategory() };
            _mockRepo.Setup(repo => repo.GetAllObservationCategory()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllObservationCategory(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ObservationCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllObservationCategory()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetObservationCategoryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedObservationCategory = new ObservationCategory { ID = testId };
            _mockRepo.Setup(repo => repo.GetObservationCategoryById(testId)).ReturnsAsync(expectedObservationCategory);

            // Act
            var result = await _controller.GetObservationCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedObservationCategory, okResult.Value);
        }

        [Fact]
        public async Task GetObservationCategoryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetObservationCategoryById(testId)).ReturnsAsync((ObservationCategory)null);

            // Act
            var result = await _controller.GetObservationCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ObservationCategory_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newObservationCategory = new ObservationCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateObservationCategory(newObservationCategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newObservationCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ObservationCategory_NullData_ReturnsBadRequest()
        {
            // Arrange
            ObservationCategory nullObservationCategory = null;

            // Act
            var result = await _controller.Create(nullObservationCategory);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ObservationCategory data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveObservationCategoryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var observationcategory = new ObservationCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveObservationCategoryForm(observationcategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveObservationCategoryForm(observationcategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveObservationCategoryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ObservationCategory nullObservationCategory = null;

            // Act
            var result = await _controller.SaveObservationCategoryForm(nullObservationCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveObservationCategoryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var observationcategory = new ObservationCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveObservationCategoryForm(observationcategory)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveObservationCategoryForm(observationcategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

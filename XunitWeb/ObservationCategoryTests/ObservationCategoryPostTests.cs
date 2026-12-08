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
    public class ObservationCategoryPostTests
    {
        private readonly Mock<IObservationCategory> _mockRepo;
        private readonly Mock<ObservationCategoryRule> _mockRule;
        private readonly ObservationCategoryController _controller;

        public ObservationCategoryPostTests()
        {
            _mockRepo = new Mock<IObservationCategory>();
            _mockRule = new Mock<ObservationCategoryRule>();
            _controller = new ObservationCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ObservationCategory_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ObservationCategory> { new ObservationCategory() };
            _mockRepo.Setup(repo => repo.GetAllObservationCategory()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ObservationCategory>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetObservationCategoryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testObservationCategory = new ObservationCategory();
            _mockRepo.Setup(repo => repo.GetObservationCategoryById(testId)).ReturnsAsync(testObservationCategory);

            // Act
            var result = await _controller.GetObservationCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ObservationCategory>(okResult.Value);
        }

        [Fact]
        public async Task GetObservationCategoryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetObservationCategoryById(testId)).ReturnsAsync((ObservationCategory)null);

            // Act
            var result = await _controller.GetObservationCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ObservationCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testObservationCategory = new ObservationCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateObservationCategory(It.IsAny<ObservationCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testObservationCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ObservationCategory_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateObservationCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testObservationCategory = new ObservationCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateObservationCategory(It.IsAny<ObservationCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateObservationCategory(testObservationCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateObservationCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testObservationCategory = new ObservationCategory();
            _mockRepo.Setup(repo => repo.UpdateObservationCategory(It.IsAny<ObservationCategory>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateObservationCategory(testObservationCategory);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveObservationCategoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testObservationCategory = new ObservationCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveObservationCategoryForm(It.IsAny<ObservationCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveObservationCategoryForm(testObservationCategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveObservationCategoryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveObservationCategoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveObservationCategoryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testObservationCategory = new ObservationCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveObservationCategoryForm(It.IsAny<ObservationCategory>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveObservationCategoryForm(testObservationCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

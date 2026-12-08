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
    public class IncidentCategoryPostTests
    {
        private readonly Mock<IIncidentCategory> _mockRepo;
        private readonly Mock<IncidentCategoryRule> _mockRule;
        private readonly IncidentCategoryController _controller;

        public IncidentCategoryPostTests()
        {
            _mockRepo = new Mock<IIncidentCategory>();
            _mockRule = new Mock<IncidentCategoryRule>();
            _controller = new IncidentCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_IncidentCategory_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<IncidentCategory> { new IncidentCategory() };
            _mockRepo.Setup(repo => repo.GetAllIncidentCategory()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<IncidentCategory>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetIncidentCategoryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testIncidentCategory = new IncidentCategory();
            _mockRepo.Setup(repo => repo.GetIncidentCategoryById(testId)).ReturnsAsync(testIncidentCategory);

            // Act
            var result = await _controller.GetIncidentCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<IncidentCategory>(okResult.Value);
        }

        [Fact]
        public async Task GetIncidentCategoryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetIncidentCategoryById(testId)).ReturnsAsync((IncidentCategory)null);

            // Act
            var result = await _controller.GetIncidentCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_IncidentCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIncidentCategory = new IncidentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateIncidentCategory(It.IsAny<IncidentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testIncidentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_IncidentCategory_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateIncidentCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testIncidentCategory = new IncidentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateIncidentCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testIncidentCategory = new IncidentCategory();
            _mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveIncidentCategoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testIncidentCategory = new IncidentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(It.IsAny<IncidentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveIncidentCategoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testIncidentCategory = new IncidentCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(It.IsAny<IncidentCategory>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

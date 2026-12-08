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
    public class EquipmentCategoryPostTests
    {
        private readonly Mock<IEquipmentCategory> _mockRepo;
        private readonly Mock<EquipmentCategoryRule> _mockRule;
        private readonly EquipmentCategoryController _controller;

        public EquipmentCategoryPostTests()
        {
            _mockRepo = new Mock<IEquipmentCategory>();
            _mockRule = new Mock<EquipmentCategoryRule>();
            _controller = new EquipmentCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_EquipmentCategory_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<EquipmentCategory> { new EquipmentCategory() };
            _mockRepo.Setup(repo => repo.GetAllEquipmentCategory()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<EquipmentCategory>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetEquipmentCategoryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testEquipmentCategory = new EquipmentCategory();
            _mockRepo.Setup(repo => repo.GetEquipmentCategoryById(testId)).ReturnsAsync(testEquipmentCategory);

            // Act
            var result = await _controller.GetEquipmentCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<EquipmentCategory>(okResult.Value);
        }

        [Fact]
        public async Task GetEquipmentCategoryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEquipmentCategoryById(testId)).ReturnsAsync((EquipmentCategory)null);

            // Act
            var result = await _controller.GetEquipmentCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_EquipmentCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEquipmentCategory = new EquipmentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateEquipmentCategory(It.IsAny<EquipmentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testEquipmentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_EquipmentCategory_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateEquipmentCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEquipmentCategory = new EquipmentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateEquipmentCategory(It.IsAny<EquipmentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateEquipmentCategory(testEquipmentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateEquipmentCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testEquipmentCategory = new EquipmentCategory();
            _mockRepo.Setup(repo => repo.UpdateEquipmentCategory(It.IsAny<EquipmentCategory>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateEquipmentCategory(testEquipmentCategory);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveEquipmentCategoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testEquipmentCategory = new EquipmentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEquipmentCategoryForm(It.IsAny<EquipmentCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEquipmentCategoryForm(testEquipmentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentCategoryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveEquipmentCategoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentCategoryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testEquipmentCategory = new EquipmentCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveEquipmentCategoryForm(It.IsAny<EquipmentCategory>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEquipmentCategoryForm(testEquipmentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

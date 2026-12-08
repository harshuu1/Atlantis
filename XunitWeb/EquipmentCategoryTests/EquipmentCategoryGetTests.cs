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
    public class EquipmentCategoryControllerTests
    {
        private readonly Mock<IEquipmentCategory> _mockRepo;
        private readonly Mock<EquipmentCategoryRule> _mockRule;
        private readonly EquipmentCategoryController _controller;

        public EquipmentCategoryControllerTests()
        {
            _mockRepo = new Mock<IEquipmentCategory>();
            _mockRule = new Mock<EquipmentCategoryRule>();
            _controller = new EquipmentCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_EquipmentCategory_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<EquipmentCategory> { new EquipmentCategory() };
            _mockRepo.Setup(repo => repo.GetAllEquipmentCategory()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllEquipmentCategory(), Times.Once);
        }

        [Fact]
        public async Task GetAll_EquipmentCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllEquipmentCategory()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetEquipmentCategoryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedEquipmentCategory = new EquipmentCategory { ID = testId };
            _mockRepo.Setup(repo => repo.GetEquipmentCategoryById(testId)).ReturnsAsync(expectedEquipmentCategory);

            // Act
            var result = await _controller.GetEquipmentCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEquipmentCategory, okResult.Value);
        }

        [Fact]
        public async Task GetEquipmentCategoryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEquipmentCategoryById(testId)).ReturnsAsync((EquipmentCategory)null);

            // Act
            var result = await _controller.GetEquipmentCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_EquipmentCategory_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newEquipmentCategory = new EquipmentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateEquipmentCategory(newEquipmentCategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newEquipmentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_EquipmentCategory_NullData_ReturnsBadRequest()
        {
            // Arrange
            EquipmentCategory nullEquipmentCategory = null;

            // Act
            var result = await _controller.Create(nullEquipmentCategory);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("EquipmentCategory data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveEquipmentCategoryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var equipmentcategory = new EquipmentCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEquipmentCategoryForm(equipmentcategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEquipmentCategoryForm(equipmentcategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentCategoryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            EquipmentCategory nullEquipmentCategory = null;

            // Act
            var result = await _controller.SaveEquipmentCategoryForm(nullEquipmentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentCategoryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var equipmentcategory = new EquipmentCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveEquipmentCategoryForm(equipmentcategory)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEquipmentCategoryForm(equipmentcategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class EquipmentRegistryPostTests
    {
        private readonly Mock<IEquipmentRegistry> _mockRepo;
        private readonly Mock<EquipmentRegistryRule> _mockRule;
        private readonly EquipmentRegistryController _controller;

        public EquipmentRegistryPostTests()
        {
            _mockRepo = new Mock<IEquipmentRegistry>();
            _mockRule = new Mock<EquipmentRegistryRule>();
            _controller = new EquipmentRegistryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_EquipmentRegistry_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<EquipmentRegistry> { new EquipmentRegistry() };
            _mockRepo.Setup(repo => repo.GetAllEquipmentRegistry()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<EquipmentRegistry>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetEquipmentRegistryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testEquipmentRegistry = new EquipmentRegistry();
            _mockRepo.Setup(repo => repo.GetEquipmentRegistryById(testId)).ReturnsAsync(testEquipmentRegistry);

            // Act
            var result = await _controller.GetEquipmentRegistryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<EquipmentRegistry>(okResult.Value);
        }

        [Fact]
        public async Task GetEquipmentRegistryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEquipmentRegistryById(testId)).ReturnsAsync((EquipmentRegistry)null);

            // Act
            var result = await _controller.GetEquipmentRegistryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_EquipmentRegistry_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEquipmentRegistry = new EquipmentRegistry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateEquipmentRegistry(It.IsAny<EquipmentRegistry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testEquipmentRegistry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_EquipmentRegistry_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateEquipmentRegistry_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEquipmentRegistry = new EquipmentRegistry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateEquipmentRegistry(It.IsAny<EquipmentRegistry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateEquipmentRegistry(testEquipmentRegistry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateEquipmentRegistry_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testEquipmentRegistry = new EquipmentRegistry();
            _mockRepo.Setup(repo => repo.UpdateEquipmentRegistry(It.IsAny<EquipmentRegistry>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateEquipmentRegistry(testEquipmentRegistry);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveEquipmentRegistryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testEquipmentRegistry = new EquipmentRegistry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEquipmentRegistryForm(It.IsAny<EquipmentRegistry>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEquipmentRegistryForm(testEquipmentRegistry);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentRegistryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveEquipmentRegistryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentRegistryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testEquipmentRegistry = new EquipmentRegistry();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveEquipmentRegistryForm(It.IsAny<EquipmentRegistry>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEquipmentRegistryForm(testEquipmentRegistry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

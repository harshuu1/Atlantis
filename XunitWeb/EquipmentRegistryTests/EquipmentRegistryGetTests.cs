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
    public class EquipmentRegistryControllerTests
    {
        private readonly Mock<IEquipmentRegistry> _mockRepo;
        private readonly Mock<EquipmentRegistryRule> _mockRule;
        private readonly EquipmentRegistryController _controller;

        public EquipmentRegistryControllerTests()
        {
            _mockRepo = new Mock<IEquipmentRegistry>();
            _mockRule = new Mock<EquipmentRegistryRule>();
            _controller = new EquipmentRegistryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_EquipmentRegistry_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<EquipmentRegistry> { new EquipmentRegistry() };
            _mockRepo.Setup(repo => repo.GetAllEquipmentRegistry()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllEquipmentRegistry(), Times.Once);
        }

        [Fact]
        public async Task GetAll_EquipmentRegistry_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllEquipmentRegistry()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetEquipmentRegistryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedEquipmentRegistry = new EquipmentRegistry { ID = testId };
            _mockRepo.Setup(repo => repo.GetEquipmentRegistryById(testId)).ReturnsAsync(expectedEquipmentRegistry);

            // Act
            var result = await _controller.GetEquipmentRegistryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEquipmentRegistry, okResult.Value);
        }

        [Fact]
        public async Task GetEquipmentRegistryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEquipmentRegistryById(testId)).ReturnsAsync((EquipmentRegistry)null);

            // Act
            var result = await _controller.GetEquipmentRegistryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_EquipmentRegistry_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newEquipmentRegistry = new EquipmentRegistry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateEquipmentRegistry(newEquipmentRegistry)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newEquipmentRegistry);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_EquipmentRegistry_NullData_ReturnsBadRequest()
        {
            // Arrange
            EquipmentRegistry nullEquipmentRegistry = null;

            // Act
            var result = await _controller.Create(nullEquipmentRegistry);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("EquipmentRegistry data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveEquipmentRegistryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var equipmentregistry = new EquipmentRegistry();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEquipmentRegistryForm(equipmentregistry)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEquipmentRegistryForm(equipmentregistry);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentRegistryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            EquipmentRegistry nullEquipmentRegistry = null;

            // Act
            var result = await _controller.SaveEquipmentRegistryForm(nullEquipmentRegistry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveEquipmentRegistryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var equipmentregistry = new EquipmentRegistry();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveEquipmentRegistryForm(equipmentregistry)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEquipmentRegistryForm(equipmentregistry);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

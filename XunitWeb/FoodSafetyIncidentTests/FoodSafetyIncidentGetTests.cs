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
    public class FoodSafetyIncidentControllerTests
    {
        private readonly Mock<IFoodSafetyIncident> _mockRepo;
        private readonly Mock<FoodSafetyIncidentRule> _mockRule;
        private readonly FoodSafetyIncidentController _controller;

        public FoodSafetyIncidentControllerTests()
        {
            _mockRepo = new Mock<IFoodSafetyIncident>();
            _mockRule = new Mock<FoodSafetyIncidentRule>();
            _controller = new FoodSafetyIncidentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_FoodSafetyIncident_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<FoodSafetyIncident> { new FoodSafetyIncident() };
            _mockRepo.Setup(repo => repo.GetAllFoodSafetyIncident()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllFoodSafetyIncident(), Times.Once);
        }

        [Fact]
        public async Task GetAll_FoodSafetyIncident_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllFoodSafetyIncident()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetFoodSafetyIncidentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedFoodSafetyIncident = new FoodSafetyIncident { ID = testId };
            _mockRepo.Setup(repo => repo.GetFoodSafetyIncidentById(testId)).ReturnsAsync(expectedFoodSafetyIncident);

            // Act
            var result = await _controller.GetFoodSafetyIncidentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedFoodSafetyIncident, okResult.Value);
        }

        [Fact]
        public async Task GetFoodSafetyIncidentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFoodSafetyIncidentById(testId)).ReturnsAsync((FoodSafetyIncident)null);

            // Act
            var result = await _controller.GetFoodSafetyIncidentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_FoodSafetyIncident_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newFoodSafetyIncident = new FoodSafetyIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateFoodSafetyIncident(newFoodSafetyIncident)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newFoodSafetyIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_FoodSafetyIncident_NullData_ReturnsBadRequest()
        {
            // Arrange
            FoodSafetyIncident nullFoodSafetyIncident = null;

            // Act
            var result = await _controller.Create(nullFoodSafetyIncident);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("FoodSafetyIncident data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var foodsafetyincident = new FoodSafetyIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFoodSafetyIncidentForm(foodsafetyincident)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(foodsafetyincident);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            FoodSafetyIncident nullFoodSafetyIncident = null;

            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(nullFoodSafetyIncident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var foodsafetyincident = new FoodSafetyIncident();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveFoodSafetyIncidentForm(foodsafetyincident)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(foodsafetyincident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

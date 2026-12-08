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
    public class FoodSafetyIncidentPostTests
    {
        private readonly Mock<IFoodSafetyIncident> _mockRepo;
        private readonly Mock<FoodSafetyIncidentRule> _mockRule;
        private readonly FoodSafetyIncidentController _controller;

        public FoodSafetyIncidentPostTests()
        {
            _mockRepo = new Mock<IFoodSafetyIncident>();
            _mockRule = new Mock<FoodSafetyIncidentRule>();
            _controller = new FoodSafetyIncidentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_FoodSafetyIncident_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<FoodSafetyIncident> { new FoodSafetyIncident() };
            _mockRepo.Setup(repo => repo.GetAllFoodSafetyIncident()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<FoodSafetyIncident>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetFoodSafetyIncidentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testFoodSafetyIncident = new FoodSafetyIncident();
            _mockRepo.Setup(repo => repo.GetFoodSafetyIncidentById(testId)).ReturnsAsync(testFoodSafetyIncident);

            // Act
            var result = await _controller.GetFoodSafetyIncidentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<FoodSafetyIncident>(okResult.Value);
        }

        [Fact]
        public async Task GetFoodSafetyIncidentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetFoodSafetyIncidentById(testId)).ReturnsAsync((FoodSafetyIncident)null);

            // Act
            var result = await _controller.GetFoodSafetyIncidentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_FoodSafetyIncident_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFoodSafetyIncident = new FoodSafetyIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateFoodSafetyIncident(It.IsAny<FoodSafetyIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testFoodSafetyIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_FoodSafetyIncident_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateFoodSafetyIncident_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testFoodSafetyIncident = new FoodSafetyIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateFoodSafetyIncident(It.IsAny<FoodSafetyIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateFoodSafetyIncident(testFoodSafetyIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateFoodSafetyIncident_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testFoodSafetyIncident = new FoodSafetyIncident();
            _mockRepo.Setup(repo => repo.UpdateFoodSafetyIncident(It.IsAny<FoodSafetyIncident>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateFoodSafetyIncident(testFoodSafetyIncident);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testFoodSafetyIncident = new FoodSafetyIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveFoodSafetyIncidentForm(It.IsAny<FoodSafetyIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(testFoodSafetyIncident);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveFoodSafetyIncidentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testFoodSafetyIncident = new FoodSafetyIncident();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveFoodSafetyIncidentForm(It.IsAny<FoodSafetyIncident>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveFoodSafetyIncidentForm(testFoodSafetyIncident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

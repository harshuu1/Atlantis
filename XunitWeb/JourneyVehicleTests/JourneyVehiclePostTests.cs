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
    public class JourneyVehiclePostTests
    {
        private readonly Mock<IJourneyVehicle> _mockRepo;
        private readonly Mock<JourneyVehicleRule> _mockRule;
        private readonly JourneyVehicleController _controller;

        public JourneyVehiclePostTests()
        {
            _mockRepo = new Mock<IJourneyVehicle>();
            _mockRule = new Mock<JourneyVehicleRule>();
            _controller = new JourneyVehicleController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_JourneyVehicle_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<JourneyVehicle> { new JourneyVehicle() };
            _mockRepo.Setup(repo => repo.GetAllJourneyVehicle()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<JourneyVehicle>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetJourneyVehicleById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testJourneyVehicle = new JourneyVehicle();
            _mockRepo.Setup(repo => repo.GetJourneyVehicleById(testId)).ReturnsAsync(testJourneyVehicle);

            // Act
            var result = await _controller.GetJourneyVehicleById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<JourneyVehicle>(okResult.Value);
        }

        [Fact]
        public async Task GetJourneyVehicleById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetJourneyVehicleById(testId)).ReturnsAsync((JourneyVehicle)null);

            // Act
            var result = await _controller.GetJourneyVehicleById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_JourneyVehicle_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testJourneyVehicle = new JourneyVehicle();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateJourneyVehicle(It.IsAny<JourneyVehicle>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testJourneyVehicle);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_JourneyVehicle_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateJourneyVehicle_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testJourneyVehicle = new JourneyVehicle();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateJourneyVehicle(It.IsAny<JourneyVehicle>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateJourneyVehicle(testJourneyVehicle);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateJourneyVehicle_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testJourneyVehicle = new JourneyVehicle();
            _mockRepo.Setup(repo => repo.UpdateJourneyVehicle(It.IsAny<JourneyVehicle>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateJourneyVehicle(testJourneyVehicle);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveJourneyVehicleForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testJourneyVehicle = new JourneyVehicle();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveJourneyVehicleForm(It.IsAny<JourneyVehicle>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveJourneyVehicleForm(testJourneyVehicle);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveJourneyVehicleForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveJourneyVehicleForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveJourneyVehicleForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testJourneyVehicle = new JourneyVehicle();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveJourneyVehicleForm(It.IsAny<JourneyVehicle>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveJourneyVehicleForm(testJourneyVehicle);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

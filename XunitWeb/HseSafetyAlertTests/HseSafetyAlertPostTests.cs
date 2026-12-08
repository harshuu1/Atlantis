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
    public class HseSafetyAlertPostTests
    {
        private readonly Mock<IHseSafetyAlert> _mockRepo;
        private readonly Mock<HseSafetyAlertRule> _mockRule;
        private readonly HseSafetyAlertController _controller;

        public HseSafetyAlertPostTests()
        {
            _mockRepo = new Mock<IHseSafetyAlert>();
            _mockRule = new Mock<HseSafetyAlertRule>();
            _controller = new HseSafetyAlertController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HseSafetyAlert_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HseSafetyAlert> { new HseSafetyAlert() };
            _mockRepo.Setup(repo => repo.GetAllHseSafetyAlert()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HseSafetyAlert>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHseSafetyAlertById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHseSafetyAlert = new HseSafetyAlert();
            _mockRepo.Setup(repo => repo.GetHseSafetyAlertById(testId)).ReturnsAsync(testHseSafetyAlert);

            // Act
            var result = await _controller.GetHseSafetyAlertById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HseSafetyAlert>(okResult.Value);
        }

        [Fact]
        public async Task GetHseSafetyAlertById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseSafetyAlertById(testId)).ReturnsAsync((HseSafetyAlert)null);

            // Act
            var result = await _controller.GetHseSafetyAlertById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HseSafetyAlert_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseSafetyAlert = new HseSafetyAlert();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHseSafetyAlert(It.IsAny<HseSafetyAlert>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHseSafetyAlert);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HseSafetyAlert_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHseSafetyAlert_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseSafetyAlert = new HseSafetyAlert();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHseSafetyAlert(It.IsAny<HseSafetyAlert>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHseSafetyAlert(testHseSafetyAlert);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHseSafetyAlert_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHseSafetyAlert = new HseSafetyAlert();
            _mockRepo.Setup(repo => repo.UpdateHseSafetyAlert(It.IsAny<HseSafetyAlert>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHseSafetyAlert(testHseSafetyAlert);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHseSafetyAlertForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHseSafetyAlert = new HseSafetyAlert();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseSafetyAlertForm(It.IsAny<HseSafetyAlert>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseSafetyAlertForm(testHseSafetyAlert);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseSafetyAlertForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHseSafetyAlertForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHseSafetyAlertForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHseSafetyAlert = new HseSafetyAlert();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHseSafetyAlertForm(It.IsAny<HseSafetyAlert>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseSafetyAlertForm(testHseSafetyAlert);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

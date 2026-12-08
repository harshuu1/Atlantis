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
    public class SafeTrackObservationPostTests
    {
        private readonly Mock<ISafeTrackObservation> _mockRepo;
        private readonly Mock<SafeTrackObservationRule> _mockRule;
        private readonly SafeTrackObservationController _controller;

        public SafeTrackObservationPostTests()
        {
            _mockRepo = new Mock<ISafeTrackObservation>();
            _mockRule = new Mock<SafeTrackObservationRule>();
            _controller = new SafeTrackObservationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_SafeTrackObservation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<SafeTrackObservation> { new SafeTrackObservation() };
            _mockRepo.Setup(repo => repo.GetAllSafeTrackObservation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<SafeTrackObservation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetSafeTrackObservationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testSafeTrackObservation = new SafeTrackObservation();
            _mockRepo.Setup(repo => repo.GetSafeTrackObservationById(testId)).ReturnsAsync(testSafeTrackObservation);

            // Act
            var result = await _controller.GetSafeTrackObservationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<SafeTrackObservation>(okResult.Value);
        }

        [Fact]
        public async Task GetSafeTrackObservationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSafeTrackObservationById(testId)).ReturnsAsync((SafeTrackObservation)null);

            // Act
            var result = await _controller.GetSafeTrackObservationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_SafeTrackObservation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSafeTrackObservation = new SafeTrackObservation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateSafeTrackObservation(It.IsAny<SafeTrackObservation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testSafeTrackObservation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_SafeTrackObservation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateSafeTrackObservation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSafeTrackObservation = new SafeTrackObservation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateSafeTrackObservation(It.IsAny<SafeTrackObservation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateSafeTrackObservation(testSafeTrackObservation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateSafeTrackObservation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testSafeTrackObservation = new SafeTrackObservation();
            _mockRepo.Setup(repo => repo.UpdateSafeTrackObservation(It.IsAny<SafeTrackObservation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateSafeTrackObservation(testSafeTrackObservation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveSafeTrackObservationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testSafeTrackObservation = new SafeTrackObservation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSafeTrackObservationForm(It.IsAny<SafeTrackObservation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSafeTrackObservationForm(testSafeTrackObservation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSafeTrackObservationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveSafeTrackObservationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveSafeTrackObservationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testSafeTrackObservation = new SafeTrackObservation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveSafeTrackObservationForm(It.IsAny<SafeTrackObservation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSafeTrackObservationForm(testSafeTrackObservation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

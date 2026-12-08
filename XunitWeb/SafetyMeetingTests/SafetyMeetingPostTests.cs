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
    public class SafetyMeetingPostTests
    {
        private readonly Mock<ISafetyMeeting> _mockRepo;
        private readonly Mock<SafetyMeetingRule> _mockRule;
        private readonly SafetyMeetingController _controller;

        public SafetyMeetingPostTests()
        {
            _mockRepo = new Mock<ISafetyMeeting>();
            _mockRule = new Mock<SafetyMeetingRule>();
            _controller = new SafetyMeetingController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_SafetyMeeting_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<SafetyMeeting> { new SafetyMeeting() };
            _mockRepo.Setup(repo => repo.GetAllSafetyMeeting()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<SafetyMeeting>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetSafetyMeetingById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testSafetyMeeting = new SafetyMeeting();
            _mockRepo.Setup(repo => repo.GetSafetyMeetingById(testId)).ReturnsAsync(testSafetyMeeting);

            // Act
            var result = await _controller.GetSafetyMeetingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<SafetyMeeting>(okResult.Value);
        }

        [Fact]
        public async Task GetSafetyMeetingById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSafetyMeetingById(testId)).ReturnsAsync((SafetyMeeting)null);

            // Act
            var result = await _controller.GetSafetyMeetingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_SafetyMeeting_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSafetyMeeting = new SafetyMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateSafetyMeeting(It.IsAny<SafetyMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testSafetyMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_SafetyMeeting_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateSafetyMeeting_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testSafetyMeeting = new SafetyMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateSafetyMeeting(It.IsAny<SafetyMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateSafetyMeeting(testSafetyMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateSafetyMeeting_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testSafetyMeeting = new SafetyMeeting();
            _mockRepo.Setup(repo => repo.UpdateSafetyMeeting(It.IsAny<SafetyMeeting>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateSafetyMeeting(testSafetyMeeting);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveSafetyMeetingForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testSafetyMeeting = new SafetyMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSafetyMeetingForm(It.IsAny<SafetyMeeting>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSafetyMeetingForm(testSafetyMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSafetyMeetingForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveSafetyMeetingForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveSafetyMeetingForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testSafetyMeeting = new SafetyMeeting();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveSafetyMeetingForm(It.IsAny<SafetyMeeting>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSafetyMeetingForm(testSafetyMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

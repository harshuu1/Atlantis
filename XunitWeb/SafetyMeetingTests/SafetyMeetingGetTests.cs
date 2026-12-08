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
    public class SafetyMeetingControllerTests
    {
        private readonly Mock<ISafetyMeeting> _mockRepo;
        private readonly Mock<SafetyMeetingRule> _mockRule;
        private readonly SafetyMeetingController _controller;

        public SafetyMeetingControllerTests()
        {
            _mockRepo = new Mock<ISafetyMeeting>();
            _mockRule = new Mock<SafetyMeetingRule>();
            _controller = new SafetyMeetingController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_SafetyMeeting_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<SafetyMeeting> { new SafetyMeeting() };
            _mockRepo.Setup(repo => repo.GetAllSafetyMeeting()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllSafetyMeeting(), Times.Once);
        }

        [Fact]
        public async Task GetAll_SafetyMeeting_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllSafetyMeeting()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetSafetyMeetingById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedSafetyMeeting = new SafetyMeeting { ID = testId };
            _mockRepo.Setup(repo => repo.GetSafetyMeetingById(testId)).ReturnsAsync(expectedSafetyMeeting);

            // Act
            var result = await _controller.GetSafetyMeetingById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedSafetyMeeting, okResult.Value);
        }

        [Fact]
        public async Task GetSafetyMeetingById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetSafetyMeetingById(testId)).ReturnsAsync((SafetyMeeting)null);

            // Act
            var result = await _controller.GetSafetyMeetingById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_SafetyMeeting_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newSafetyMeeting = new SafetyMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateSafetyMeeting(newSafetyMeeting)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newSafetyMeeting);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_SafetyMeeting_NullData_ReturnsBadRequest()
        {
            // Arrange
            SafetyMeeting nullSafetyMeeting = null;

            // Act
            var result = await _controller.Create(nullSafetyMeeting);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("SafetyMeeting data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveSafetyMeetingForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var safetymeeting = new SafetyMeeting();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveSafetyMeetingForm(safetymeeting)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveSafetyMeetingForm(safetymeeting);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveSafetyMeetingForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            SafetyMeeting nullSafetyMeeting = null;

            // Act
            var result = await _controller.SaveSafetyMeetingForm(nullSafetyMeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveSafetyMeetingForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var safetymeeting = new SafetyMeeting();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveSafetyMeetingForm(safetymeeting)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveSafetyMeetingForm(safetymeeting);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

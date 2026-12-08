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
    public class MeetingCategoryControllerTests
    {
        private readonly Mock<IMeetingCategory> _mockRepo;
        private readonly Mock<MeetingCategoryRule> _mockRule;
        private readonly MeetingCategoryController _controller;

        public MeetingCategoryControllerTests()
        {
            _mockRepo = new Mock<IMeetingCategory>();
            _mockRule = new Mock<MeetingCategoryRule>();
            _controller = new MeetingCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_MeetingCategory_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<MeetingCategory> { new MeetingCategory() };
            _mockRepo.Setup(repo => repo.GetAllMeetingCategory()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllMeetingCategory(), Times.Once);
        }

        [Fact]
        public async Task GetAll_MeetingCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllMeetingCategory()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetMeetingCategoryById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedMeetingCategory = new MeetingCategory { ID = testId };
            _mockRepo.Setup(repo => repo.GetMeetingCategoryById(testId)).ReturnsAsync(expectedMeetingCategory);

            // Act
            var result = await _controller.GetMeetingCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedMeetingCategory, okResult.Value);
        }

        [Fact]
        public async Task GetMeetingCategoryById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMeetingCategoryById(testId)).ReturnsAsync((MeetingCategory)null);

            // Act
            var result = await _controller.GetMeetingCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_MeetingCategory_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newMeetingCategory = new MeetingCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateMeetingCategory(newMeetingCategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newMeetingCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_MeetingCategory_NullData_ReturnsBadRequest()
        {
            // Arrange
            MeetingCategory nullMeetingCategory = null;

            // Act
            var result = await _controller.Create(nullMeetingCategory);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("MeetingCategory data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveMeetingCategoryForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var meetingcategory = new MeetingCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMeetingCategoryForm(meetingcategory)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMeetingCategoryForm(meetingcategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMeetingCategoryForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            MeetingCategory nullMeetingCategory = null;

            // Act
            var result = await _controller.SaveMeetingCategoryForm(nullMeetingCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveMeetingCategoryForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var meetingcategory = new MeetingCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveMeetingCategoryForm(meetingcategory)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMeetingCategoryForm(meetingcategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

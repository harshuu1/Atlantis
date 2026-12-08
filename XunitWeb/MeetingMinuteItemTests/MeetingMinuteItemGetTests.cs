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
    public class MeetingMinuteItemControllerTests
    {
        private readonly Mock<IMeetingMinuteItem> _mockRepo;
        private readonly Mock<MeetingMinuteItemRule> _mockRule;
        private readonly MeetingMinuteItemController _controller;

        public MeetingMinuteItemControllerTests()
        {
            _mockRepo = new Mock<IMeetingMinuteItem>();
            _mockRule = new Mock<MeetingMinuteItemRule>();
            _controller = new MeetingMinuteItemController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_MeetingMinuteItem_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<MeetingMinuteItem> { new MeetingMinuteItem() };
            _mockRepo.Setup(repo => repo.GetAllMeetingMinuteItem()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllMeetingMinuteItem(), Times.Once);
        }

        [Fact]
        public async Task GetAll_MeetingMinuteItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllMeetingMinuteItem()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetMeetingMinuteItemById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedMeetingMinuteItem = new MeetingMinuteItem { ID = testId };
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemById(testId)).ReturnsAsync(expectedMeetingMinuteItem);

            // Act
            var result = await _controller.GetMeetingMinuteItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedMeetingMinuteItem, okResult.Value);
        }

        [Fact]
        public async Task GetMeetingMinuteItemById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemById(testId)).ReturnsAsync((MeetingMinuteItem)null);

            // Act
            var result = await _controller.GetMeetingMinuteItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetMeetingMinuteItemBySafetyMeetingId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<MeetingMinuteItem> { new MeetingMinuteItem() };
            var pagedResult = new PagedResult<MeetingMinuteItem> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<MeetingMinuteItem>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetMeetingMinuteItemBySafetyMeetingId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take)).ReturnsAsync((PagedResult<MeetingMinuteItem>)null);

            // Act
            var result = await _controller.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_MeetingMinuteItem_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newMeetingMinuteItem = new MeetingMinuteItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateMeetingMinuteItem(newMeetingMinuteItem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newMeetingMinuteItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_MeetingMinuteItem_NullData_ReturnsBadRequest()
        {
            // Arrange
            MeetingMinuteItem nullMeetingMinuteItem = null;

            // Act
            var result = await _controller.Create(nullMeetingMinuteItem);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("MeetingMinuteItem data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveMeetingMinuteItemForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var meetingminuteitem = new MeetingMinuteItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMeetingMinuteItemForm(meetingminuteitem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(meetingminuteitem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMeetingMinuteItemForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            MeetingMinuteItem nullMeetingMinuteItem = null;

            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(nullMeetingMinuteItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveMeetingMinuteItemForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var meetingminuteitem = new MeetingMinuteItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveMeetingMinuteItemForm(meetingminuteitem)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(meetingminuteitem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

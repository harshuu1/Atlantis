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
    public class MeetingMinuteItemPostTests
    {
        private readonly Mock<IMeetingMinuteItem> _mockRepo;
        private readonly Mock<MeetingMinuteItemRule> _mockRule;
        private readonly MeetingMinuteItemController _controller;

        public MeetingMinuteItemPostTests()
        {
            _mockRepo = new Mock<IMeetingMinuteItem>();
            _mockRule = new Mock<MeetingMinuteItemRule>();
            _controller = new MeetingMinuteItemController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_MeetingMinuteItem_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<MeetingMinuteItem> { new MeetingMinuteItem() };
            _mockRepo.Setup(repo => repo.GetAllMeetingMinuteItem()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<MeetingMinuteItem>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetMeetingMinuteItemById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testMeetingMinuteItem = new MeetingMinuteItem();
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemById(testId)).ReturnsAsync(testMeetingMinuteItem);

            // Act
            var result = await _controller.GetMeetingMinuteItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<MeetingMinuteItem>(okResult.Value);
        }

        [Fact]
        public async Task GetMeetingMinuteItemById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemById(testId)).ReturnsAsync((MeetingMinuteItem)null);

            // Act
            var result = await _controller.GetMeetingMinuteItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetMeetingMinuteItemBySafetyMeetingId Tests

        [Fact]
        public async Task GetMeetingMinuteItemBySafetyMeetingId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<MeetingMinuteItem> { new MeetingMinuteItem() };
            var pagedResult = new PagedResult<MeetingMinuteItem> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetMeetingMinuteItemBySafetyMeetingId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<MeetingMinuteItem>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<MeetingMinuteItem>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetMeetingMinuteItemBySafetyMeetingId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_MeetingMinuteItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMeetingMinuteItem = new MeetingMinuteItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateMeetingMinuteItem(It.IsAny<MeetingMinuteItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testMeetingMinuteItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_MeetingMinuteItem_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateMeetingMinuteItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMeetingMinuteItem = new MeetingMinuteItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateMeetingMinuteItem(It.IsAny<MeetingMinuteItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateMeetingMinuteItem(testMeetingMinuteItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateMeetingMinuteItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testMeetingMinuteItem = new MeetingMinuteItem();
            _mockRepo.Setup(repo => repo.UpdateMeetingMinuteItem(It.IsAny<MeetingMinuteItem>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateMeetingMinuteItem(testMeetingMinuteItem);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveMeetingMinuteItemForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testMeetingMinuteItem = new MeetingMinuteItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMeetingMinuteItemForm(It.IsAny<MeetingMinuteItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(testMeetingMinuteItem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMeetingMinuteItemForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveMeetingMinuteItemForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testMeetingMinuteItem = new MeetingMinuteItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveMeetingMinuteItemForm(It.IsAny<MeetingMinuteItem>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMeetingMinuteItemForm(testMeetingMinuteItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

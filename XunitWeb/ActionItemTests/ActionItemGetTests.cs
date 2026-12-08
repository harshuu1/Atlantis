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
    public class ActionItemControllerTests
    {
        private readonly Mock<IActionItem> _mockRepo;
        private readonly Mock<ActionItemRule> _mockRule;
        private readonly ActionItemController _controller;

        public ActionItemControllerTests()
        {
            _mockRepo = new Mock<IActionItem>();
            _mockRule = new Mock<ActionItemRule>();
            _controller = new ActionItemController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ActionItem_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ActionItem> { new ActionItem() };
            _mockRepo.Setup(repo => repo.GetAllActionItem()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllActionItem(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ActionItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllActionItem()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetActionItemById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedActionItem = new ActionItem { ID = testId };
            _mockRepo.Setup(repo => repo.GetActionItemById(testId)).ReturnsAsync(expectedActionItem);

            // Act
            var result = await _controller.GetActionItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedActionItem, okResult.Value);
        }

        [Fact]
        public async Task GetActionItemById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetActionItemById(testId)).ReturnsAsync((ActionItem)null);

            // Act
            var result = await _controller.GetActionItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ActionItem_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newActionItem = new ActionItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateActionItem(newActionItem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newActionItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ActionItem_NullData_ReturnsBadRequest()
        {
            // Arrange
            ActionItem nullActionItem = null;

            // Act
            var result = await _controller.Create(nullActionItem);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ActionItem data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveActionItemForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var actionitem = new ActionItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveActionItemForm(actionitem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveActionItemForm(actionitem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveActionItemForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ActionItem nullActionItem = null;

            // Act
            var result = await _controller.SaveActionItemForm(nullActionItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveActionItemForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var actionitem = new ActionItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveActionItemForm(actionitem)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveActionItemForm(actionitem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

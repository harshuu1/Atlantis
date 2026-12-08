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
    public class ActionItemPostTests
    {
        private readonly Mock<IActionItem> _mockRepo;
        private readonly Mock<ActionItemRule> _mockRule;
        private readonly ActionItemController _controller;

        public ActionItemPostTests()
        {
            _mockRepo = new Mock<IActionItem>();
            _mockRule = new Mock<ActionItemRule>();
            _controller = new ActionItemController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ActionItem_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ActionItem> { new ActionItem() };
            _mockRepo.Setup(repo => repo.GetAllActionItem()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ActionItem>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetActionItemById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testActionItem = new ActionItem();
            _mockRepo.Setup(repo => repo.GetActionItemById(testId)).ReturnsAsync(testActionItem);

            // Act
            var result = await _controller.GetActionItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ActionItem>(okResult.Value);
        }

        [Fact]
        public async Task GetActionItemById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetActionItemById(testId)).ReturnsAsync((ActionItem)null);

            // Act
            var result = await _controller.GetActionItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ActionItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testActionItem = new ActionItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateActionItem(It.IsAny<ActionItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testActionItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ActionItem_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateActionItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testActionItem = new ActionItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateActionItem(It.IsAny<ActionItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateActionItem(testActionItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateActionItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testActionItem = new ActionItem();
            _mockRepo.Setup(repo => repo.UpdateActionItem(It.IsAny<ActionItem>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateActionItem(testActionItem);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveActionItemForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testActionItem = new ActionItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveActionItemForm(It.IsAny<ActionItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveActionItemForm(testActionItem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveActionItemForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveActionItemForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveActionItemForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testActionItem = new ActionItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveActionItemForm(It.IsAny<ActionItem>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveActionItemForm(testActionItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

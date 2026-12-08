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
    public class ActionPriorityPostTests
    {
        private readonly Mock<IActionPriority> _mockRepo;
        private readonly Mock<ActionPriorityRule> _mockRule;
        private readonly ActionPriorityController _controller;

        public ActionPriorityPostTests()
        {
            _mockRepo = new Mock<IActionPriority>();
            _mockRule = new Mock<ActionPriorityRule>();
            _controller = new ActionPriorityController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ActionPriority_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ActionPriority> { new ActionPriority() };
            _mockRepo.Setup(repo => repo.GetAllActionPriority()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ActionPriority>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetActionPriorityById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testActionPriority = new ActionPriority();
            _mockRepo.Setup(repo => repo.GetActionPriorityById(testId)).ReturnsAsync(testActionPriority);

            // Act
            var result = await _controller.GetActionPriorityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ActionPriority>(okResult.Value);
        }

        [Fact]
        public async Task GetActionPriorityById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetActionPriorityById(testId)).ReturnsAsync((ActionPriority)null);

            // Act
            var result = await _controller.GetActionPriorityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ActionPriority_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testActionPriority = new ActionPriority();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateActionPriority(It.IsAny<ActionPriority>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testActionPriority);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ActionPriority_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateActionPriority_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testActionPriority = new ActionPriority();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateActionPriority(It.IsAny<ActionPriority>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateActionPriority(testActionPriority);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateActionPriority_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testActionPriority = new ActionPriority();
            _mockRepo.Setup(repo => repo.UpdateActionPriority(It.IsAny<ActionPriority>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateActionPriority(testActionPriority);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveActionPriorityForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testActionPriority = new ActionPriority();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveActionPriorityForm(It.IsAny<ActionPriority>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveActionPriorityForm(testActionPriority);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveActionPriorityForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveActionPriorityForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveActionPriorityForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testActionPriority = new ActionPriority();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveActionPriorityForm(It.IsAny<ActionPriority>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveActionPriorityForm(testActionPriority);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

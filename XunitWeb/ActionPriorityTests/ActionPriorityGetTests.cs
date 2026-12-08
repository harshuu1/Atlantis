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
    public class ActionPriorityControllerTests
    {
        private readonly Mock<IActionPriority> _mockRepo;
        private readonly Mock<ActionPriorityRule> _mockRule;
        private readonly ActionPriorityController _controller;

        public ActionPriorityControllerTests()
        {
            _mockRepo = new Mock<IActionPriority>();
            _mockRule = new Mock<ActionPriorityRule>();
            _controller = new ActionPriorityController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ActionPriority_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ActionPriority> { new ActionPriority() };
            _mockRepo.Setup(repo => repo.GetAllActionPriority()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllActionPriority(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ActionPriority_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllActionPriority()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetActionPriorityById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedActionPriority = new ActionPriority { ID = testId };
            _mockRepo.Setup(repo => repo.GetActionPriorityById(testId)).ReturnsAsync(expectedActionPriority);

            // Act
            var result = await _controller.GetActionPriorityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedActionPriority, okResult.Value);
        }

        [Fact]
        public async Task GetActionPriorityById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetActionPriorityById(testId)).ReturnsAsync((ActionPriority)null);

            // Act
            var result = await _controller.GetActionPriorityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ActionPriority_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newActionPriority = new ActionPriority();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateActionPriority(newActionPriority)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newActionPriority);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ActionPriority_NullData_ReturnsBadRequest()
        {
            // Arrange
            ActionPriority nullActionPriority = null;

            // Act
            var result = await _controller.Create(nullActionPriority);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ActionPriority data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveActionPriorityForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var actionpriority = new ActionPriority();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveActionPriorityForm(actionpriority)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveActionPriorityForm(actionpriority);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveActionPriorityForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ActionPriority nullActionPriority = null;

            // Act
            var result = await _controller.SaveActionPriorityForm(nullActionPriority);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveActionPriorityForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var actionpriority = new ActionPriority();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveActionPriorityForm(actionpriority)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveActionPriorityForm(actionpriority);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

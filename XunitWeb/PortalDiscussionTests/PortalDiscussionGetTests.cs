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
    public class PortalDiscussionControllerTests
    {
        private readonly Mock<IPortalDiscussion> _mockRepo;
        private readonly Mock<PortalDiscussionRule> _mockRule;
        private readonly PortalDiscussionController _controller;

        public PortalDiscussionControllerTests()
        {
            _mockRepo = new Mock<IPortalDiscussion>();
            _mockRule = new Mock<PortalDiscussionRule>();
            _controller = new PortalDiscussionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PortalDiscussion_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PortalDiscussion> { new PortalDiscussion() };
            _mockRepo.Setup(repo => repo.GetAllPortalDiscussion()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPortalDiscussion(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PortalDiscussion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPortalDiscussion()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPortalDiscussionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPortalDiscussion = new PortalDiscussion { ID = testId };
            _mockRepo.Setup(repo => repo.GetPortalDiscussionById(testId)).ReturnsAsync(expectedPortalDiscussion);

            // Act
            var result = await _controller.GetPortalDiscussionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPortalDiscussion, okResult.Value);
        }

        [Fact]
        public async Task GetPortalDiscussionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPortalDiscussionById(testId)).ReturnsAsync((PortalDiscussion)null);

            // Act
            var result = await _controller.GetPortalDiscussionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PortalDiscussion_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPortalDiscussion = new PortalDiscussion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePortalDiscussion(newPortalDiscussion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPortalDiscussion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PortalDiscussion_NullData_ReturnsBadRequest()
        {
            // Arrange
            PortalDiscussion nullPortalDiscussion = null;

            // Act
            var result = await _controller.Create(nullPortalDiscussion);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PortalDiscussion data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePortalDiscussionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var portaldiscussion = new PortalDiscussion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePortalDiscussionForm(portaldiscussion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePortalDiscussionForm(portaldiscussion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePortalDiscussionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PortalDiscussion nullPortalDiscussion = null;

            // Act
            var result = await _controller.SavePortalDiscussionForm(nullPortalDiscussion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePortalDiscussionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var portaldiscussion = new PortalDiscussion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePortalDiscussionForm(portaldiscussion)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePortalDiscussionForm(portaldiscussion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

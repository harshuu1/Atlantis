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
    public class PortalDiscussionPostTests
    {
        private readonly Mock<IPortalDiscussion> _mockRepo;
        private readonly Mock<PortalDiscussionRule> _mockRule;
        private readonly PortalDiscussionController _controller;

        public PortalDiscussionPostTests()
        {
            _mockRepo = new Mock<IPortalDiscussion>();
            _mockRule = new Mock<PortalDiscussionRule>();
            _controller = new PortalDiscussionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PortalDiscussion_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PortalDiscussion> { new PortalDiscussion() };
            _mockRepo.Setup(repo => repo.GetAllPortalDiscussion()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PortalDiscussion>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPortalDiscussionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPortalDiscussion = new PortalDiscussion();
            _mockRepo.Setup(repo => repo.GetPortalDiscussionById(testId)).ReturnsAsync(testPortalDiscussion);

            // Act
            var result = await _controller.GetPortalDiscussionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PortalDiscussion>(okResult.Value);
        }

        [Fact]
        public async Task GetPortalDiscussionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPortalDiscussionById(testId)).ReturnsAsync((PortalDiscussion)null);

            // Act
            var result = await _controller.GetPortalDiscussionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PortalDiscussion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPortalDiscussion = new PortalDiscussion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePortalDiscussion(It.IsAny<PortalDiscussion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPortalDiscussion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PortalDiscussion_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePortalDiscussion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPortalDiscussion = new PortalDiscussion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePortalDiscussion(It.IsAny<PortalDiscussion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePortalDiscussion(testPortalDiscussion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePortalDiscussion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPortalDiscussion = new PortalDiscussion();
            _mockRepo.Setup(repo => repo.UpdatePortalDiscussion(It.IsAny<PortalDiscussion>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePortalDiscussion(testPortalDiscussion);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePortalDiscussionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPortalDiscussion = new PortalDiscussion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePortalDiscussionForm(It.IsAny<PortalDiscussion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePortalDiscussionForm(testPortalDiscussion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePortalDiscussionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePortalDiscussionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePortalDiscussionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPortalDiscussion = new PortalDiscussion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePortalDiscussionForm(It.IsAny<PortalDiscussion>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePortalDiscussionForm(testPortalDiscussion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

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
    public class HazardControlItemControllerTests
    {
        private readonly Mock<IHazardControlItem> _mockRepo;
        private readonly Mock<HazardControlItemRule> _mockRule;
        private readonly HazardControlItemController _controller;

        public HazardControlItemControllerTests()
        {
            _mockRepo = new Mock<IHazardControlItem>();
            _mockRule = new Mock<HazardControlItemRule>();
            _controller = new HazardControlItemController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HazardControlItem_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HazardControlItem> { new HazardControlItem() };
            _mockRepo.Setup(repo => repo.GetAllHazardControlItem()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHazardControlItem(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HazardControlItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHazardControlItem()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHazardControlItemById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHazardControlItem = new HazardControlItem { ID = testId };
            _mockRepo.Setup(repo => repo.GetHazardControlItemById(testId)).ReturnsAsync(expectedHazardControlItem);

            // Act
            var result = await _controller.GetHazardControlItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHazardControlItem, okResult.Value);
        }

        [Fact]
        public async Task GetHazardControlItemById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHazardControlItemById(testId)).ReturnsAsync((HazardControlItem)null);

            // Act
            var result = await _controller.GetHazardControlItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetHazardControlItemByRiskAssessmentId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<HazardControlItem> { new HazardControlItem() };
            var pagedResult = new PagedResult<HazardControlItem> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetHazardControlItemByRiskAssessmentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetHazardControlItemByRiskAssessmentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<HazardControlItem>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetHazardControlItemByRiskAssessmentId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetHazardControlItemByRiskAssessmentId(testId, skip, take)).ReturnsAsync((PagedResult<HazardControlItem>)null);

            // Act
            var result = await _controller.GetHazardControlItemByRiskAssessmentId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HazardControlItem_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHazardControlItem = new HazardControlItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHazardControlItem(newHazardControlItem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHazardControlItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HazardControlItem_NullData_ReturnsBadRequest()
        {
            // Arrange
            HazardControlItem nullHazardControlItem = null;

            // Act
            var result = await _controller.Create(nullHazardControlItem);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HazardControlItem data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHazardControlItemForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hazardcontrolitem = new HazardControlItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHazardControlItemForm(hazardcontrolitem)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHazardControlItemForm(hazardcontrolitem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHazardControlItemForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HazardControlItem nullHazardControlItem = null;

            // Act
            var result = await _controller.SaveHazardControlItemForm(nullHazardControlItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHazardControlItemForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hazardcontrolitem = new HazardControlItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHazardControlItemForm(hazardcontrolitem)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHazardControlItemForm(hazardcontrolitem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

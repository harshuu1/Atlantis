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
    public class HazardControlItemPostTests
    {
        private readonly Mock<IHazardControlItem> _mockRepo;
        private readonly Mock<HazardControlItemRule> _mockRule;
        private readonly HazardControlItemController _controller;

        public HazardControlItemPostTests()
        {
            _mockRepo = new Mock<IHazardControlItem>();
            _mockRule = new Mock<HazardControlItemRule>();
            _controller = new HazardControlItemController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HazardControlItem_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HazardControlItem> { new HazardControlItem() };
            _mockRepo.Setup(repo => repo.GetAllHazardControlItem()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HazardControlItem>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHazardControlItemById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHazardControlItem = new HazardControlItem();
            _mockRepo.Setup(repo => repo.GetHazardControlItemById(testId)).ReturnsAsync(testHazardControlItem);

            // Act
            var result = await _controller.GetHazardControlItemById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HazardControlItem>(okResult.Value);
        }

        [Fact]
        public async Task GetHazardControlItemById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHazardControlItemById(testId)).ReturnsAsync((HazardControlItem)null);

            // Act
            var result = await _controller.GetHazardControlItemById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetHazardControlItemByRiskAssessmentId Tests

        [Fact]
        public async Task GetHazardControlItemByRiskAssessmentId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<HazardControlItem> { new HazardControlItem() };
            var pagedResult = new PagedResult<HazardControlItem> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetHazardControlItemByRiskAssessmentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetHazardControlItemByRiskAssessmentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<HazardControlItem>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<HazardControlItem>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetHazardControlItemByRiskAssessmentId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HazardControlItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHazardControlItem = new HazardControlItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHazardControlItem(It.IsAny<HazardControlItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHazardControlItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HazardControlItem_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHazardControlItem_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHazardControlItem = new HazardControlItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHazardControlItem(It.IsAny<HazardControlItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHazardControlItem(testHazardControlItem);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHazardControlItem_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHazardControlItem = new HazardControlItem();
            _mockRepo.Setup(repo => repo.UpdateHazardControlItem(It.IsAny<HazardControlItem>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHazardControlItem(testHazardControlItem);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHazardControlItemForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHazardControlItem = new HazardControlItem();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHazardControlItemForm(It.IsAny<HazardControlItem>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHazardControlItemForm(testHazardControlItem);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHazardControlItemForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHazardControlItemForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHazardControlItemForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHazardControlItem = new HazardControlItem();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHazardControlItemForm(It.IsAny<HazardControlItem>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHazardControlItemForm(testHazardControlItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

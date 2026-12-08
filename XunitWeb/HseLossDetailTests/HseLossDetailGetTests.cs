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
    public class HseLossDetailControllerTests
    {
        private readonly Mock<IHseLossDetail> _mockRepo;
        private readonly Mock<HseLossDetailRule> _mockRule;
        private readonly HseLossDetailController _controller;

        public HseLossDetailControllerTests()
        {
            _mockRepo = new Mock<IHseLossDetail>();
            _mockRule = new Mock<HseLossDetailRule>();
            _controller = new HseLossDetailController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_HseLossDetail_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<HseLossDetail> { new HseLossDetail() };
            _mockRepo.Setup(repo => repo.GetAllHseLossDetail()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllHseLossDetail(), Times.Once);
        }

        [Fact]
        public async Task GetAll_HseLossDetail_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllHseLossDetail()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetHseLossDetailById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedHseLossDetail = new HseLossDetail { ID = testId };
            _mockRepo.Setup(repo => repo.GetHseLossDetailById(testId)).ReturnsAsync(expectedHseLossDetail);

            // Act
            var result = await _controller.GetHseLossDetailById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedHseLossDetail, okResult.Value);
        }

        [Fact]
        public async Task GetHseLossDetailById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseLossDetailById(testId)).ReturnsAsync((HseLossDetail)null);

            // Act
            var result = await _controller.GetHseLossDetailById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetHseLossDetailByHseIncidentId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<HseLossDetail> { new HseLossDetail() };
            var pagedResult = new PagedResult<HseLossDetail> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetHseLossDetailByHseIncidentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetHseLossDetailByHseIncidentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<HseLossDetail>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetHseLossDetailByHseIncidentId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetHseLossDetailByHseIncidentId(testId, skip, take)).ReturnsAsync((PagedResult<HseLossDetail>)null);

            // Act
            var result = await _controller.GetHseLossDetailByHseIncidentId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_HseLossDetail_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newHseLossDetail = new HseLossDetail();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateHseLossDetail(newHseLossDetail)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newHseLossDetail);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_HseLossDetail_NullData_ReturnsBadRequest()
        {
            // Arrange
            HseLossDetail nullHseLossDetail = null;

            // Act
            var result = await _controller.Create(nullHseLossDetail);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("HseLossDetail data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveHseLossDetailForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var hselossdetail = new HseLossDetail();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseLossDetailForm(hselossdetail)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseLossDetailForm(hselossdetail);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseLossDetailForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            HseLossDetail nullHseLossDetail = null;

            // Act
            var result = await _controller.SaveHseLossDetailForm(nullHseLossDetail);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveHseLossDetailForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var hselossdetail = new HseLossDetail();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveHseLossDetailForm(hselossdetail)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseLossDetailForm(hselossdetail);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

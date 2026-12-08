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
    public class HseLossDetailPostTests
    {
        private readonly Mock<IHseLossDetail> _mockRepo;
        private readonly Mock<HseLossDetailRule> _mockRule;
        private readonly HseLossDetailController _controller;

        public HseLossDetailPostTests()
        {
            _mockRepo = new Mock<IHseLossDetail>();
            _mockRule = new Mock<HseLossDetailRule>();
            _controller = new HseLossDetailController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HseLossDetail_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HseLossDetail> { new HseLossDetail() };
            _mockRepo.Setup(repo => repo.GetAllHseLossDetail()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HseLossDetail>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHseLossDetailById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHseLossDetail = new HseLossDetail();
            _mockRepo.Setup(repo => repo.GetHseLossDetailById(testId)).ReturnsAsync(testHseLossDetail);

            // Act
            var result = await _controller.GetHseLossDetailById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HseLossDetail>(okResult.Value);
        }

        [Fact]
        public async Task GetHseLossDetailById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseLossDetailById(testId)).ReturnsAsync((HseLossDetail)null);

            // Act
            var result = await _controller.GetHseLossDetailById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetHseLossDetailByHseIncidentId Tests

        [Fact]
        public async Task GetHseLossDetailByHseIncidentId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<HseLossDetail> { new HseLossDetail() };
            var pagedResult = new PagedResult<HseLossDetail> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetHseLossDetailByHseIncidentId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetHseLossDetailByHseIncidentId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<HseLossDetail>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<HseLossDetail>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetHseLossDetailByHseIncidentId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HseLossDetail_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseLossDetail = new HseLossDetail();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHseLossDetail(It.IsAny<HseLossDetail>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHseLossDetail);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HseLossDetail_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHseLossDetail_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseLossDetail = new HseLossDetail();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHseLossDetail(It.IsAny<HseLossDetail>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHseLossDetail(testHseLossDetail);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHseLossDetail_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHseLossDetail = new HseLossDetail();
            _mockRepo.Setup(repo => repo.UpdateHseLossDetail(It.IsAny<HseLossDetail>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHseLossDetail(testHseLossDetail);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHseLossDetailForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHseLossDetail = new HseLossDetail();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseLossDetailForm(It.IsAny<HseLossDetail>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseLossDetailForm(testHseLossDetail);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseLossDetailForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHseLossDetailForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHseLossDetailForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHseLossDetail = new HseLossDetail();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHseLossDetailForm(It.IsAny<HseLossDetail>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseLossDetailForm(testHseLossDetail);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

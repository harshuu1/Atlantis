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
    public class ChecklistResponsePostTests
    {
        private readonly Mock<IChecklistResponse> _mockRepo;
        private readonly Mock<ChecklistResponseRule> _mockRule;
        private readonly ChecklistResponseController _controller;

        public ChecklistResponsePostTests()
        {
            _mockRepo = new Mock<IChecklistResponse>();
            _mockRule = new Mock<ChecklistResponseRule>();
            _controller = new ChecklistResponseController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ChecklistResponse_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ChecklistResponse> { new ChecklistResponse() };
            _mockRepo.Setup(repo => repo.GetAllChecklistResponse()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ChecklistResponse>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetChecklistResponseById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testChecklistResponse = new ChecklistResponse();
            _mockRepo.Setup(repo => repo.GetChecklistResponseById(testId)).ReturnsAsync(testChecklistResponse);

            // Act
            var result = await _controller.GetChecklistResponseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ChecklistResponse>(okResult.Value);
        }

        [Fact]
        public async Task GetChecklistResponseById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChecklistResponseById(testId)).ReturnsAsync((ChecklistResponse)null);

            // Act
            var result = await _controller.GetChecklistResponseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetChecklistResponseByComplianceExecutionId Tests

        [Fact]
        public async Task GetChecklistResponseByComplianceExecutionId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<ChecklistResponse> { new ChecklistResponse() };
            var pagedResult = new PagedResult<ChecklistResponse> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetChecklistResponseByComplianceExecutionId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetChecklistResponseByComplianceExecutionId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<ChecklistResponse>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<ChecklistResponse>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetChecklistResponseByComplianceExecutionId_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetChecklistResponseByComplianceExecutionId(testId, skip, take)).ReturnsAsync((PagedResult<ChecklistResponse>)null);

            // Act
            var result = await _controller.GetChecklistResponseByComplianceExecutionId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ChecklistResponse_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChecklistResponse = new ChecklistResponse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateChecklistResponse(It.IsAny<ChecklistResponse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testChecklistResponse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ChecklistResponse_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateChecklistResponse_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChecklistResponse = new ChecklistResponse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateChecklistResponse(It.IsAny<ChecklistResponse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateChecklistResponse(testChecklistResponse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateChecklistResponse_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testChecklistResponse = new ChecklistResponse();
            _mockRepo.Setup(repo => repo.UpdateChecklistResponse(It.IsAny<ChecklistResponse>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateChecklistResponse(testChecklistResponse);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveChecklistResponseForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testChecklistResponse = new ChecklistResponse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChecklistResponseForm(It.IsAny<ChecklistResponse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChecklistResponseForm(testChecklistResponse);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChecklistResponseForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveChecklistResponseForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveChecklistResponseForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testChecklistResponse = new ChecklistResponse();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveChecklistResponseForm(It.IsAny<ChecklistResponse>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChecklistResponseForm(testChecklistResponse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

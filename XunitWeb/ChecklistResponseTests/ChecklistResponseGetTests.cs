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
    public class ChecklistResponseControllerTests
    {
        private readonly Mock<IChecklistResponse> _mockRepo;
        private readonly Mock<ChecklistResponseRule> _mockRule;
        private readonly ChecklistResponseController _controller;

        public ChecklistResponseControllerTests()
        {
            _mockRepo = new Mock<IChecklistResponse>();
            _mockRule = new Mock<ChecklistResponseRule>();
            _controller = new ChecklistResponseController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ChecklistResponse_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ChecklistResponse> { new ChecklistResponse() };
            _mockRepo.Setup(repo => repo.GetAllChecklistResponse()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllChecklistResponse(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ChecklistResponse_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllChecklistResponse()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetChecklistResponseById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedChecklistResponse = new ChecklistResponse { ID = testId };
            _mockRepo.Setup(repo => repo.GetChecklistResponseById(testId)).ReturnsAsync(expectedChecklistResponse);

            // Act
            var result = await _controller.GetChecklistResponseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedChecklistResponse, okResult.Value);
        }

        [Fact]
        public async Task GetChecklistResponseById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChecklistResponseById(testId)).ReturnsAsync((ChecklistResponse)null);

            // Act
            var result = await _controller.GetChecklistResponseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetChecklistResponseByComplianceExecutionId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<ChecklistResponse> { new ChecklistResponse() };
            var pagedResult = new PagedResult<ChecklistResponse> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetChecklistResponseByComplianceExecutionId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetChecklistResponseByComplianceExecutionId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<ChecklistResponse>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetChecklistResponseByComplianceExecutionId_InvalidId_ReturnsNotFound()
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

        [Fact]
        public async Task Create_ChecklistResponse_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newChecklistResponse = new ChecklistResponse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateChecklistResponse(newChecklistResponse)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newChecklistResponse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ChecklistResponse_NullData_ReturnsBadRequest()
        {
            // Arrange
            ChecklistResponse nullChecklistResponse = null;

            // Act
            var result = await _controller.Create(nullChecklistResponse);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ChecklistResponse data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveChecklistResponseForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var checklistresponse = new ChecklistResponse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChecklistResponseForm(checklistresponse)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChecklistResponseForm(checklistresponse);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChecklistResponseForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ChecklistResponse nullChecklistResponse = null;

            // Act
            var result = await _controller.SaveChecklistResponseForm(nullChecklistResponse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveChecklistResponseForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var checklistresponse = new ChecklistResponse();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveChecklistResponseForm(checklistresponse)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChecklistResponseForm(checklistresponse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

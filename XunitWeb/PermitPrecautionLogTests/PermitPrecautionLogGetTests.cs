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
    public class PermitPrecautionLogControllerTests
    {
        private readonly Mock<IPermitPrecautionLog> _mockRepo;
        private readonly Mock<PermitPrecautionLogRule> _mockRule;
        private readonly PermitPrecautionLogController _controller;

        public PermitPrecautionLogControllerTests()
        {
            _mockRepo = new Mock<IPermitPrecautionLog>();
            _mockRule = new Mock<PermitPrecautionLogRule>();
            _controller = new PermitPrecautionLogController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PermitPrecautionLog_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PermitPrecautionLog> { new PermitPrecautionLog() };
            _mockRepo.Setup(repo => repo.GetAllPermitPrecautionLog()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPermitPrecautionLog(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PermitPrecautionLog_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPermitPrecautionLog()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionLogById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPermitPrecautionLog = new PermitPrecautionLog { ID = testId };
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogById(testId)).ReturnsAsync(expectedPermitPrecautionLog);

            // Act
            var result = await _controller.GetPermitPrecautionLogById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPermitPrecautionLog, okResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionLogById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogById(testId)).ReturnsAsync((PermitPrecautionLog)null);

            // Act
            var result = await _controller.GetPermitPrecautionLogById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetPermitPrecautionLogByPermitToWorkId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<PermitPrecautionLog> { new PermitPrecautionLog() };
            var pagedResult = new PagedResult<PermitPrecautionLog> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<PermitPrecautionLog>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetPermitPrecautionLogByPermitToWorkId_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take)).ReturnsAsync((PagedResult<PermitPrecautionLog>)null);

            // Act
            var result = await _controller.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PermitPrecautionLog_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPermitPrecautionLog = new PermitPrecautionLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePermitPrecautionLog(newPermitPrecautionLog)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPermitPrecautionLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PermitPrecautionLog_NullData_ReturnsBadRequest()
        {
            // Arrange
            PermitPrecautionLog nullPermitPrecautionLog = null;

            // Act
            var result = await _controller.Create(nullPermitPrecautionLog);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PermitPrecautionLog data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePermitPrecautionLogForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var permitprecautionlog = new PermitPrecautionLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionLogForm(permitprecautionlog)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionLogForm(permitprecautionlog);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionLogForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PermitPrecautionLog nullPermitPrecautionLog = null;

            // Act
            var result = await _controller.SavePermitPrecautionLogForm(nullPermitPrecautionLog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionLogForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var permitprecautionlog = new PermitPrecautionLog();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionLogForm(permitprecautionlog)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionLogForm(permitprecautionlog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

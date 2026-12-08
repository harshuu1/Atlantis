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
    public class PermitPrecautionLogPostTests
    {
        private readonly Mock<IPermitPrecautionLog> _mockRepo;
        private readonly Mock<PermitPrecautionLogRule> _mockRule;
        private readonly PermitPrecautionLogController _controller;

        public PermitPrecautionLogPostTests()
        {
            _mockRepo = new Mock<IPermitPrecautionLog>();
            _mockRule = new Mock<PermitPrecautionLogRule>();
            _controller = new PermitPrecautionLogController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PermitPrecautionLog_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PermitPrecautionLog> { new PermitPrecautionLog() };
            _mockRepo.Setup(repo => repo.GetAllPermitPrecautionLog()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PermitPrecautionLog>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPermitPrecautionLogById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPermitPrecautionLog = new PermitPrecautionLog();
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogById(testId)).ReturnsAsync(testPermitPrecautionLog);

            // Act
            var result = await _controller.GetPermitPrecautionLogById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PermitPrecautionLog>(okResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionLogById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogById(testId)).ReturnsAsync((PermitPrecautionLog)null);

            // Act
            var result = await _controller.GetPermitPrecautionLogById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetPermitPrecautionLogByPermitToWorkId Tests

        [Fact]
        public async Task GetPermitPrecautionLogByPermitToWorkId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<PermitPrecautionLog> { new PermitPrecautionLog() };
            var pagedResult = new PagedResult<PermitPrecautionLog> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetPermitPrecautionLogByPermitToWorkId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<PermitPrecautionLog>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<PermitPrecautionLog>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetPermitPrecautionLogByPermitToWorkId_WithInvalidId_ReturnsNotFound()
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

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PermitPrecautionLog_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitPrecautionLog = new PermitPrecautionLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePermitPrecautionLog(It.IsAny<PermitPrecautionLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPermitPrecautionLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PermitPrecautionLog_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePermitPrecautionLog_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitPrecautionLog = new PermitPrecautionLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePermitPrecautionLog(It.IsAny<PermitPrecautionLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePermitPrecautionLog(testPermitPrecautionLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePermitPrecautionLog_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPermitPrecautionLog = new PermitPrecautionLog();
            _mockRepo.Setup(repo => repo.UpdatePermitPrecautionLog(It.IsAny<PermitPrecautionLog>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePermitPrecautionLog(testPermitPrecautionLog);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePermitPrecautionLogForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPermitPrecautionLog = new PermitPrecautionLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionLogForm(It.IsAny<PermitPrecautionLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionLogForm(testPermitPrecautionLog);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionLogForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePermitPrecautionLogForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionLogForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPermitPrecautionLog = new PermitPrecautionLog();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionLogForm(It.IsAny<PermitPrecautionLog>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionLogForm(testPermitPrecautionLog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

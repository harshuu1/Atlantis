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
    public class PermitToWorkPostTests
    {
        private readonly Mock<IPermitToWork> _mockRepo;
        private readonly Mock<PermitToWorkRule> _mockRule;
        private readonly PermitToWorkController _controller;

        public PermitToWorkPostTests()
        {
            _mockRepo = new Mock<IPermitToWork>();
            _mockRule = new Mock<PermitToWorkRule>();
            _controller = new PermitToWorkController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PermitToWork_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PermitToWork> { new PermitToWork() };
            _mockRepo.Setup(repo => repo.GetAllPermitToWork()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PermitToWork>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPermitToWorkById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPermitToWork = new PermitToWork();
            _mockRepo.Setup(repo => repo.GetPermitToWorkById(testId)).ReturnsAsync(testPermitToWork);

            // Act
            var result = await _controller.GetPermitToWorkById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PermitToWork>(okResult.Value);
        }

        [Fact]
        public async Task GetPermitToWorkById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitToWorkById(testId)).ReturnsAsync((PermitToWork)null);

            // Act
            var result = await _controller.GetPermitToWorkById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PermitToWork_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitToWork = new PermitToWork();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePermitToWork(It.IsAny<PermitToWork>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPermitToWork);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PermitToWork_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePermitToWork_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitToWork = new PermitToWork();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePermitToWork(It.IsAny<PermitToWork>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePermitToWork(testPermitToWork);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePermitToWork_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPermitToWork = new PermitToWork();
            _mockRepo.Setup(repo => repo.UpdatePermitToWork(It.IsAny<PermitToWork>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePermitToWork(testPermitToWork);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePermitToWorkForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPermitToWork = new PermitToWork();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitToWorkForm(It.IsAny<PermitToWork>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitToWorkForm(testPermitToWork);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitToWorkForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePermitToWorkForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePermitToWorkForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPermitToWork = new PermitToWork();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePermitToWorkForm(It.IsAny<PermitToWork>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitToWorkForm(testPermitToWork);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

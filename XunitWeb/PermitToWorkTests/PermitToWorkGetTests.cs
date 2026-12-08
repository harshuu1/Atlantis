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
    public class PermitToWorkControllerTests
    {
        private readonly Mock<IPermitToWork> _mockRepo;
        private readonly Mock<PermitToWorkRule> _mockRule;
        private readonly PermitToWorkController _controller;

        public PermitToWorkControllerTests()
        {
            _mockRepo = new Mock<IPermitToWork>();
            _mockRule = new Mock<PermitToWorkRule>();
            _controller = new PermitToWorkController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PermitToWork_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PermitToWork> { new PermitToWork() };
            _mockRepo.Setup(repo => repo.GetAllPermitToWork()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPermitToWork(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PermitToWork_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPermitToWork()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPermitToWorkById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPermitToWork = new PermitToWork { ID = testId };
            _mockRepo.Setup(repo => repo.GetPermitToWorkById(testId)).ReturnsAsync(expectedPermitToWork);

            // Act
            var result = await _controller.GetPermitToWorkById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPermitToWork, okResult.Value);
        }

        [Fact]
        public async Task GetPermitToWorkById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitToWorkById(testId)).ReturnsAsync((PermitToWork)null);

            // Act
            var result = await _controller.GetPermitToWorkById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PermitToWork_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPermitToWork = new PermitToWork();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePermitToWork(newPermitToWork)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPermitToWork);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PermitToWork_NullData_ReturnsBadRequest()
        {
            // Arrange
            PermitToWork nullPermitToWork = null;

            // Act
            var result = await _controller.Create(nullPermitToWork);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PermitToWork data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePermitToWorkForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var permittowork = new PermitToWork();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitToWorkForm(permittowork)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitToWorkForm(permittowork);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitToWorkForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PermitToWork nullPermitToWork = null;

            // Act
            var result = await _controller.SavePermitToWorkForm(nullPermitToWork);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePermitToWorkForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var permittowork = new PermitToWork();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePermitToWorkForm(permittowork)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitToWorkForm(permittowork);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

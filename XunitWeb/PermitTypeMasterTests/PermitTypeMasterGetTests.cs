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
    public class PermitTypeMasterControllerTests
    {
        private readonly Mock<IPermitTypeMaster> _mockRepo;
        private readonly Mock<PermitTypeMasterRule> _mockRule;
        private readonly PermitTypeMasterController _controller;

        public PermitTypeMasterControllerTests()
        {
            _mockRepo = new Mock<IPermitTypeMaster>();
            _mockRule = new Mock<PermitTypeMasterRule>();
            _controller = new PermitTypeMasterController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PermitTypeMaster_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PermitTypeMaster> { new PermitTypeMaster() };
            _mockRepo.Setup(repo => repo.GetAllPermitTypeMaster()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPermitTypeMaster(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PermitTypeMaster_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPermitTypeMaster()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPermitTypeMasterById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPermitTypeMaster = new PermitTypeMaster { ID = testId };
            _mockRepo.Setup(repo => repo.GetPermitTypeMasterById(testId)).ReturnsAsync(expectedPermitTypeMaster);

            // Act
            var result = await _controller.GetPermitTypeMasterById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPermitTypeMaster, okResult.Value);
        }

        [Fact]
        public async Task GetPermitTypeMasterById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitTypeMasterById(testId)).ReturnsAsync((PermitTypeMaster)null);

            // Act
            var result = await _controller.GetPermitTypeMasterById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PermitTypeMaster_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPermitTypeMaster = new PermitTypeMaster();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePermitTypeMaster(newPermitTypeMaster)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPermitTypeMaster);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PermitTypeMaster_NullData_ReturnsBadRequest()
        {
            // Arrange
            PermitTypeMaster nullPermitTypeMaster = null;

            // Act
            var result = await _controller.Create(nullPermitTypeMaster);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PermitTypeMaster data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePermitTypeMasterForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var permittypemaster = new PermitTypeMaster();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitTypeMasterForm(permittypemaster)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitTypeMasterForm(permittypemaster);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitTypeMasterForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PermitTypeMaster nullPermitTypeMaster = null;

            // Act
            var result = await _controller.SavePermitTypeMasterForm(nullPermitTypeMaster);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePermitTypeMasterForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var permittypemaster = new PermitTypeMaster();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePermitTypeMasterForm(permittypemaster)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitTypeMasterForm(permittypemaster);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

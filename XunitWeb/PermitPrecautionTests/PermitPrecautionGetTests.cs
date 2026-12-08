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
    public class PermitPrecautionControllerTests
    {
        private readonly Mock<IPermitPrecaution> _mockRepo;
        private readonly Mock<PermitPrecautionRule> _mockRule;
        private readonly PermitPrecautionController _controller;

        public PermitPrecautionControllerTests()
        {
            _mockRepo = new Mock<IPermitPrecaution>();
            _mockRule = new Mock<PermitPrecautionRule>();
            _controller = new PermitPrecautionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_PermitPrecaution_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<PermitPrecaution> { new PermitPrecaution() };
            _mockRepo.Setup(repo => repo.GetAllPermitPrecaution()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllPermitPrecaution(), Times.Once);
        }

        [Fact]
        public async Task GetAll_PermitPrecaution_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllPermitPrecaution()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedPermitPrecaution = new PermitPrecaution { ID = testId };
            _mockRepo.Setup(repo => repo.GetPermitPrecautionById(testId)).ReturnsAsync(expectedPermitPrecaution);

            // Act
            var result = await _controller.GetPermitPrecautionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedPermitPrecaution, okResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitPrecautionById(testId)).ReturnsAsync((PermitPrecaution)null);

            // Act
            var result = await _controller.GetPermitPrecautionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_PermitPrecaution_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newPermitPrecaution = new PermitPrecaution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreatePermitPrecaution(newPermitPrecaution)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newPermitPrecaution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_PermitPrecaution_NullData_ReturnsBadRequest()
        {
            // Arrange
            PermitPrecaution nullPermitPrecaution = null;

            // Act
            var result = await _controller.Create(nullPermitPrecaution);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("PermitPrecaution data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SavePermitPrecautionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var permitprecaution = new PermitPrecaution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionForm(permitprecaution)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionForm(permitprecaution);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            PermitPrecaution nullPermitPrecaution = null;

            // Act
            var result = await _controller.SavePermitPrecautionForm(nullPermitPrecaution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var permitprecaution = new PermitPrecaution();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionForm(permitprecaution)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionForm(permitprecaution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

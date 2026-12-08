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
    public class RootCauseFactorPostTests
    {
        private readonly Mock<IRootCauseFactor> _mockRepo;
        private readonly Mock<RootCauseFactorRule> _mockRule;
        private readonly RootCauseFactorController _controller;

        public RootCauseFactorPostTests()
        {
            _mockRepo = new Mock<IRootCauseFactor>();
            _mockRule = new Mock<RootCauseFactorRule>();
            _controller = new RootCauseFactorController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_RootCauseFactor_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<RootCauseFactor> { new RootCauseFactor() };
            _mockRepo.Setup(repo => repo.GetAllRootCauseFactor()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<RootCauseFactor>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetRootCauseFactorById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testRootCauseFactor = new RootCauseFactor();
            _mockRepo.Setup(repo => repo.GetRootCauseFactorById(testId)).ReturnsAsync(testRootCauseFactor);

            // Act
            var result = await _controller.GetRootCauseFactorById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<RootCauseFactor>(okResult.Value);
        }

        [Fact]
        public async Task GetRootCauseFactorById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRootCauseFactorById(testId)).ReturnsAsync((RootCauseFactor)null);

            // Act
            var result = await _controller.GetRootCauseFactorById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_RootCauseFactor_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRootCauseFactor = new RootCauseFactor();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateRootCauseFactor(It.IsAny<RootCauseFactor>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testRootCauseFactor);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_RootCauseFactor_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateRootCauseFactor_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRootCauseFactor = new RootCauseFactor();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateRootCauseFactor(It.IsAny<RootCauseFactor>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateRootCauseFactor(testRootCauseFactor);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateRootCauseFactor_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testRootCauseFactor = new RootCauseFactor();
            _mockRepo.Setup(repo => repo.UpdateRootCauseFactor(It.IsAny<RootCauseFactor>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateRootCauseFactor(testRootCauseFactor);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveRootCauseFactorForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testRootCauseFactor = new RootCauseFactor();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRootCauseFactorForm(It.IsAny<RootCauseFactor>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRootCauseFactorForm(testRootCauseFactor);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRootCauseFactorForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveRootCauseFactorForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveRootCauseFactorForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testRootCauseFactor = new RootCauseFactor();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveRootCauseFactorForm(It.IsAny<RootCauseFactor>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRootCauseFactorForm(testRootCauseFactor);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

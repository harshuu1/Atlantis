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
    public class PermitPrecautionPostTests
    {
        private readonly Mock<IPermitPrecaution> _mockRepo;
        private readonly Mock<PermitPrecautionRule> _mockRule;
        private readonly PermitPrecautionController _controller;

        public PermitPrecautionPostTests()
        {
            _mockRepo = new Mock<IPermitPrecaution>();
            _mockRule = new Mock<PermitPrecautionRule>();
            _controller = new PermitPrecautionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PermitPrecaution_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PermitPrecaution> { new PermitPrecaution() };
            _mockRepo.Setup(repo => repo.GetAllPermitPrecaution()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PermitPrecaution>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPermitPrecautionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPermitPrecaution = new PermitPrecaution();
            _mockRepo.Setup(repo => repo.GetPermitPrecautionById(testId)).ReturnsAsync(testPermitPrecaution);

            // Act
            var result = await _controller.GetPermitPrecautionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PermitPrecaution>(okResult.Value);
        }

        [Fact]
        public async Task GetPermitPrecautionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitPrecautionById(testId)).ReturnsAsync((PermitPrecaution)null);

            // Act
            var result = await _controller.GetPermitPrecautionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PermitPrecaution_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitPrecaution = new PermitPrecaution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePermitPrecaution(It.IsAny<PermitPrecaution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPermitPrecaution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PermitPrecaution_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePermitPrecaution_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitPrecaution = new PermitPrecaution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePermitPrecaution(It.IsAny<PermitPrecaution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePermitPrecaution(testPermitPrecaution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePermitPrecaution_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPermitPrecaution = new PermitPrecaution();
            _mockRepo.Setup(repo => repo.UpdatePermitPrecaution(It.IsAny<PermitPrecaution>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePermitPrecaution(testPermitPrecaution);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePermitPrecautionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPermitPrecaution = new PermitPrecaution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionForm(It.IsAny<PermitPrecaution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionForm(testPermitPrecaution);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePermitPrecautionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePermitPrecautionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPermitPrecaution = new PermitPrecaution();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePermitPrecautionForm(It.IsAny<PermitPrecaution>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitPrecautionForm(testPermitPrecaution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

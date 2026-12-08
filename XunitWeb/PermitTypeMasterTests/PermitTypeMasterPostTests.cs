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
    public class PermitTypeMasterPostTests
    {
        private readonly Mock<IPermitTypeMaster> _mockRepo;
        private readonly Mock<PermitTypeMasterRule> _mockRule;
        private readonly PermitTypeMasterController _controller;

        public PermitTypeMasterPostTests()
        {
            _mockRepo = new Mock<IPermitTypeMaster>();
            _mockRule = new Mock<PermitTypeMasterRule>();
            _controller = new PermitTypeMasterController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_PermitTypeMaster_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<PermitTypeMaster> { new PermitTypeMaster() };
            _mockRepo.Setup(repo => repo.GetAllPermitTypeMaster()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<PermitTypeMaster>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetPermitTypeMasterById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testPermitTypeMaster = new PermitTypeMaster();
            _mockRepo.Setup(repo => repo.GetPermitTypeMasterById(testId)).ReturnsAsync(testPermitTypeMaster);

            // Act
            var result = await _controller.GetPermitTypeMasterById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PermitTypeMaster>(okResult.Value);
        }

        [Fact]
        public async Task GetPermitTypeMasterById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetPermitTypeMasterById(testId)).ReturnsAsync((PermitTypeMaster)null);

            // Act
            var result = await _controller.GetPermitTypeMasterById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_PermitTypeMaster_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitTypeMaster = new PermitTypeMaster();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreatePermitTypeMaster(It.IsAny<PermitTypeMaster>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testPermitTypeMaster);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_PermitTypeMaster_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdatePermitTypeMaster_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testPermitTypeMaster = new PermitTypeMaster();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdatePermitTypeMaster(It.IsAny<PermitTypeMaster>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdatePermitTypeMaster(testPermitTypeMaster);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdatePermitTypeMaster_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testPermitTypeMaster = new PermitTypeMaster();
            _mockRepo.Setup(repo => repo.UpdatePermitTypeMaster(It.IsAny<PermitTypeMaster>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdatePermitTypeMaster(testPermitTypeMaster);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SavePermitTypeMasterForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testPermitTypeMaster = new PermitTypeMaster();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SavePermitTypeMasterForm(It.IsAny<PermitTypeMaster>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SavePermitTypeMasterForm(testPermitTypeMaster);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SavePermitTypeMasterForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SavePermitTypeMasterForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SavePermitTypeMasterForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testPermitTypeMaster = new PermitTypeMaster();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SavePermitTypeMasterForm(It.IsAny<PermitTypeMaster>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SavePermitTypeMasterForm(testPermitTypeMaster);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

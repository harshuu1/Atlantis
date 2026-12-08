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
    public class ChangeManagementPostTests
    {
        private readonly Mock<IChangeManagement> _mockRepo;
        private readonly Mock<ChangeManagementRule> _mockRule;
        private readonly ChangeManagementController _controller;

        public ChangeManagementPostTests()
        {
            _mockRepo = new Mock<IChangeManagement>();
            _mockRule = new Mock<ChangeManagementRule>();
            _controller = new ChangeManagementController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ChangeManagement_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ChangeManagement> { new ChangeManagement() };
            _mockRepo.Setup(repo => repo.GetAllChangeManagement()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ChangeManagement>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetChangeManagementById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testChangeManagement = new ChangeManagement();
            _mockRepo.Setup(repo => repo.GetChangeManagementById(testId)).ReturnsAsync(testChangeManagement);

            // Act
            var result = await _controller.GetChangeManagementById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ChangeManagement>(okResult.Value);
        }

        [Fact]
        public async Task GetChangeManagementById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChangeManagementById(testId)).ReturnsAsync((ChangeManagement)null);

            // Act
            var result = await _controller.GetChangeManagementById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ChangeManagement_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChangeManagement = new ChangeManagement();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateChangeManagement(It.IsAny<ChangeManagement>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testChangeManagement);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ChangeManagement_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateChangeManagement_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChangeManagement = new ChangeManagement();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateChangeManagement(It.IsAny<ChangeManagement>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateChangeManagement(testChangeManagement);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateChangeManagement_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testChangeManagement = new ChangeManagement();
            _mockRepo.Setup(repo => repo.UpdateChangeManagement(It.IsAny<ChangeManagement>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateChangeManagement(testChangeManagement);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveChangeManagementForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testChangeManagement = new ChangeManagement();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChangeManagementForm(It.IsAny<ChangeManagement>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChangeManagementForm(testChangeManagement);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChangeManagementForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveChangeManagementForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveChangeManagementForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testChangeManagement = new ChangeManagement();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveChangeManagementForm(It.IsAny<ChangeManagement>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChangeManagementForm(testChangeManagement);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

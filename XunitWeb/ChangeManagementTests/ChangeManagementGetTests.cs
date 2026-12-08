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
    public class ChangeManagementControllerTests
    {
        private readonly Mock<IChangeManagement> _mockRepo;
        private readonly Mock<ChangeManagementRule> _mockRule;
        private readonly ChangeManagementController _controller;

        public ChangeManagementControllerTests()
        {
            _mockRepo = new Mock<IChangeManagement>();
            _mockRule = new Mock<ChangeManagementRule>();
            _controller = new ChangeManagementController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ChangeManagement_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ChangeManagement> { new ChangeManagement() };
            _mockRepo.Setup(repo => repo.GetAllChangeManagement()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllChangeManagement(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ChangeManagement_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllChangeManagement()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetChangeManagementById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedChangeManagement = new ChangeManagement { ID = testId };
            _mockRepo.Setup(repo => repo.GetChangeManagementById(testId)).ReturnsAsync(expectedChangeManagement);

            // Act
            var result = await _controller.GetChangeManagementById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedChangeManagement, okResult.Value);
        }

        [Fact]
        public async Task GetChangeManagementById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChangeManagementById(testId)).ReturnsAsync((ChangeManagement)null);

            // Act
            var result = await _controller.GetChangeManagementById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ChangeManagement_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newChangeManagement = new ChangeManagement();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateChangeManagement(newChangeManagement)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newChangeManagement);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ChangeManagement_NullData_ReturnsBadRequest()
        {
            // Arrange
            ChangeManagement nullChangeManagement = null;

            // Act
            var result = await _controller.Create(nullChangeManagement);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ChangeManagement data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveChangeManagementForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var changemanagement = new ChangeManagement();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChangeManagementForm(changemanagement)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChangeManagementForm(changemanagement);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChangeManagementForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ChangeManagement nullChangeManagement = null;

            // Act
            var result = await _controller.SaveChangeManagementForm(nullChangeManagement);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveChangeManagementForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var changemanagement = new ChangeManagement();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveChangeManagementForm(changemanagement)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChangeManagementForm(changemanagement);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

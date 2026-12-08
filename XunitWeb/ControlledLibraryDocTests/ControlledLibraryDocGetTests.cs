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
    public class ControlledLibraryDocControllerTests
    {
        private readonly Mock<IControlledLibraryDoc> _mockRepo;
        private readonly Mock<ControlledLibraryDocRule> _mockRule;
        private readonly ControlledLibraryDocController _controller;

        public ControlledLibraryDocControllerTests()
        {
            _mockRepo = new Mock<IControlledLibraryDoc>();
            _mockRule = new Mock<ControlledLibraryDocRule>();
            _controller = new ControlledLibraryDocController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ControlledLibraryDoc_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ControlledLibraryDoc> { new ControlledLibraryDoc() };
            _mockRepo.Setup(repo => repo.GetAllControlledLibraryDoc()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllControlledLibraryDoc(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ControlledLibraryDoc_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllControlledLibraryDoc()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetControlledLibraryDocById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedControlledLibraryDoc = new ControlledLibraryDoc { ID = testId };
            _mockRepo.Setup(repo => repo.GetControlledLibraryDocById(testId)).ReturnsAsync(expectedControlledLibraryDoc);

            // Act
            var result = await _controller.GetControlledLibraryDocById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedControlledLibraryDoc, okResult.Value);
        }

        [Fact]
        public async Task GetControlledLibraryDocById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetControlledLibraryDocById(testId)).ReturnsAsync((ControlledLibraryDoc)null);

            // Act
            var result = await _controller.GetControlledLibraryDocById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ControlledLibraryDoc_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newControlledLibraryDoc = new ControlledLibraryDoc();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateControlledLibraryDoc(newControlledLibraryDoc)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newControlledLibraryDoc);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ControlledLibraryDoc_NullData_ReturnsBadRequest()
        {
            // Arrange
            ControlledLibraryDoc nullControlledLibraryDoc = null;

            // Act
            var result = await _controller.Create(nullControlledLibraryDoc);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ControlledLibraryDoc data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveControlledLibraryDocForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var controlledlibrarydoc = new ControlledLibraryDoc();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveControlledLibraryDocForm(controlledlibrarydoc)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveControlledLibraryDocForm(controlledlibrarydoc);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveControlledLibraryDocForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ControlledLibraryDoc nullControlledLibraryDoc = null;

            // Act
            var result = await _controller.SaveControlledLibraryDocForm(nullControlledLibraryDoc);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveControlledLibraryDocForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var controlledlibrarydoc = new ControlledLibraryDoc();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveControlledLibraryDocForm(controlledlibrarydoc)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveControlledLibraryDocForm(controlledlibrarydoc);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

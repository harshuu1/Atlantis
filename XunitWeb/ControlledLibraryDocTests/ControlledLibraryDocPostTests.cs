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
    public class ControlledLibraryDocPostTests
    {
        private readonly Mock<IControlledLibraryDoc> _mockRepo;
        private readonly Mock<ControlledLibraryDocRule> _mockRule;
        private readonly ControlledLibraryDocController _controller;

        public ControlledLibraryDocPostTests()
        {
            _mockRepo = new Mock<IControlledLibraryDoc>();
            _mockRule = new Mock<ControlledLibraryDocRule>();
            _controller = new ControlledLibraryDocController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ControlledLibraryDoc_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ControlledLibraryDoc> { new ControlledLibraryDoc() };
            _mockRepo.Setup(repo => repo.GetAllControlledLibraryDoc()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ControlledLibraryDoc>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetControlledLibraryDocById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            _mockRepo.Setup(repo => repo.GetControlledLibraryDocById(testId)).ReturnsAsync(testControlledLibraryDoc);

            // Act
            var result = await _controller.GetControlledLibraryDocById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ControlledLibraryDoc>(okResult.Value);
        }

        [Fact]
        public async Task GetControlledLibraryDocById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetControlledLibraryDocById(testId)).ReturnsAsync((ControlledLibraryDoc)null);

            // Act
            var result = await _controller.GetControlledLibraryDocById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ControlledLibraryDoc_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateControlledLibraryDoc(It.IsAny<ControlledLibraryDoc>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testControlledLibraryDoc);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ControlledLibraryDoc_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateControlledLibraryDoc_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateControlledLibraryDoc(It.IsAny<ControlledLibraryDoc>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateControlledLibraryDoc(testControlledLibraryDoc);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateControlledLibraryDoc_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            _mockRepo.Setup(repo => repo.UpdateControlledLibraryDoc(It.IsAny<ControlledLibraryDoc>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateControlledLibraryDoc(testControlledLibraryDoc);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveControlledLibraryDocForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveControlledLibraryDocForm(It.IsAny<ControlledLibraryDoc>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveControlledLibraryDocForm(testControlledLibraryDoc);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveControlledLibraryDocForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveControlledLibraryDocForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveControlledLibraryDocForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testControlledLibraryDoc = new ControlledLibraryDoc();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveControlledLibraryDocForm(It.IsAny<ControlledLibraryDoc>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveControlledLibraryDocForm(testControlledLibraryDoc);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

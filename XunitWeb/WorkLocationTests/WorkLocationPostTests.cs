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
    public class WorkLocationPostTests
    {
        private readonly Mock<IWorkLocation> _mockRepo;
        private readonly Mock<WorkLocationRule> _mockRule;
        private readonly WorkLocationController _controller;

        public WorkLocationPostTests()
        {
            _mockRepo = new Mock<IWorkLocation>();
            _mockRule = new Mock<WorkLocationRule>();
            _controller = new WorkLocationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_WorkLocation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<WorkLocation> { new WorkLocation() };
            _mockRepo.Setup(repo => repo.GetAllWorkLocation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<WorkLocation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetWorkLocationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testWorkLocation = new WorkLocation();
            _mockRepo.Setup(repo => repo.GetWorkLocationById(testId)).ReturnsAsync(testWorkLocation);

            // Act
            var result = await _controller.GetWorkLocationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<WorkLocation>(okResult.Value);
        }

        [Fact]
        public async Task GetWorkLocationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetWorkLocationById(testId)).ReturnsAsync((WorkLocation)null);

            // Act
            var result = await _controller.GetWorkLocationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_WorkLocation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testWorkLocation = new WorkLocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateWorkLocation(It.IsAny<WorkLocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testWorkLocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_WorkLocation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateWorkLocation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testWorkLocation = new WorkLocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateWorkLocation(It.IsAny<WorkLocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateWorkLocation(testWorkLocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateWorkLocation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testWorkLocation = new WorkLocation();
            _mockRepo.Setup(repo => repo.UpdateWorkLocation(It.IsAny<WorkLocation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateWorkLocation(testWorkLocation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveWorkLocationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testWorkLocation = new WorkLocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveWorkLocationForm(It.IsAny<WorkLocation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveWorkLocationForm(testWorkLocation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveWorkLocationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveWorkLocationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveWorkLocationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testWorkLocation = new WorkLocation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveWorkLocationForm(It.IsAny<WorkLocation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveWorkLocationForm(testWorkLocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

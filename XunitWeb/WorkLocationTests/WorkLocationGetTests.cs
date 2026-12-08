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
    public class WorkLocationControllerTests
    {
        private readonly Mock<IWorkLocation> _mockRepo;
        private readonly Mock<WorkLocationRule> _mockRule;
        private readonly WorkLocationController _controller;

        public WorkLocationControllerTests()
        {
            _mockRepo = new Mock<IWorkLocation>();
            _mockRule = new Mock<WorkLocationRule>();
            _controller = new WorkLocationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_WorkLocation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<WorkLocation> { new WorkLocation() };
            _mockRepo.Setup(repo => repo.GetAllWorkLocation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllWorkLocation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_WorkLocation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllWorkLocation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetWorkLocationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedWorkLocation = new WorkLocation { ID = testId };
            _mockRepo.Setup(repo => repo.GetWorkLocationById(testId)).ReturnsAsync(expectedWorkLocation);

            // Act
            var result = await _controller.GetWorkLocationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedWorkLocation, okResult.Value);
        }

        [Fact]
        public async Task GetWorkLocationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetWorkLocationById(testId)).ReturnsAsync((WorkLocation)null);

            // Act
            var result = await _controller.GetWorkLocationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_WorkLocation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newWorkLocation = new WorkLocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateWorkLocation(newWorkLocation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newWorkLocation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_WorkLocation_NullData_ReturnsBadRequest()
        {
            // Arrange
            WorkLocation nullWorkLocation = null;

            // Act
            var result = await _controller.Create(nullWorkLocation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("WorkLocation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveWorkLocationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var worklocation = new WorkLocation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveWorkLocationForm(worklocation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveWorkLocationForm(worklocation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveWorkLocationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            WorkLocation nullWorkLocation = null;

            // Act
            var result = await _controller.SaveWorkLocationForm(nullWorkLocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveWorkLocationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var worklocation = new WorkLocation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveWorkLocationForm(worklocation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveWorkLocationForm(worklocation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

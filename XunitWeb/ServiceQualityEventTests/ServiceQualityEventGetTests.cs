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
    public class ServiceQualityEventControllerTests
    {
        private readonly Mock<IServiceQualityEvent> _mockRepo;
        private readonly Mock<ServiceQualityEventRule> _mockRule;
        private readonly ServiceQualityEventController _controller;

        public ServiceQualityEventControllerTests()
        {
            _mockRepo = new Mock<IServiceQualityEvent>();
            _mockRule = new Mock<ServiceQualityEventRule>();
            _controller = new ServiceQualityEventController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ServiceQualityEvent_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ServiceQualityEvent> { new ServiceQualityEvent() };
            _mockRepo.Setup(repo => repo.GetAllServiceQualityEvent()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllServiceQualityEvent(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ServiceQualityEvent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllServiceQualityEvent()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetServiceQualityEventById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedServiceQualityEvent = new ServiceQualityEvent { ID = testId };
            _mockRepo.Setup(repo => repo.GetServiceQualityEventById(testId)).ReturnsAsync(expectedServiceQualityEvent);

            // Act
            var result = await _controller.GetServiceQualityEventById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedServiceQualityEvent, okResult.Value);
        }

        [Fact]
        public async Task GetServiceQualityEventById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetServiceQualityEventById(testId)).ReturnsAsync((ServiceQualityEvent)null);

            // Act
            var result = await _controller.GetServiceQualityEventById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ServiceQualityEvent_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newServiceQualityEvent = new ServiceQualityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateServiceQualityEvent(newServiceQualityEvent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newServiceQualityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ServiceQualityEvent_NullData_ReturnsBadRequest()
        {
            // Arrange
            ServiceQualityEvent nullServiceQualityEvent = null;

            // Act
            var result = await _controller.Create(nullServiceQualityEvent);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ServiceQualityEvent data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveServiceQualityEventForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var servicequalityevent = new ServiceQualityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveServiceQualityEventForm(servicequalityevent)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveServiceQualityEventForm(servicequalityevent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveServiceQualityEventForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ServiceQualityEvent nullServiceQualityEvent = null;

            // Act
            var result = await _controller.SaveServiceQualityEventForm(nullServiceQualityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveServiceQualityEventForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var servicequalityevent = new ServiceQualityEvent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveServiceQualityEventForm(servicequalityevent)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveServiceQualityEventForm(servicequalityevent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

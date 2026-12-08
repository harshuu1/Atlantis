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
    public class ServiceQualityEventPostTests
    {
        private readonly Mock<IServiceQualityEvent> _mockRepo;
        private readonly Mock<ServiceQualityEventRule> _mockRule;
        private readonly ServiceQualityEventController _controller;

        public ServiceQualityEventPostTests()
        {
            _mockRepo = new Mock<IServiceQualityEvent>();
            _mockRule = new Mock<ServiceQualityEventRule>();
            _controller = new ServiceQualityEventController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ServiceQualityEvent_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ServiceQualityEvent> { new ServiceQualityEvent() };
            _mockRepo.Setup(repo => repo.GetAllServiceQualityEvent()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ServiceQualityEvent>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetServiceQualityEventById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testServiceQualityEvent = new ServiceQualityEvent();
            _mockRepo.Setup(repo => repo.GetServiceQualityEventById(testId)).ReturnsAsync(testServiceQualityEvent);

            // Act
            var result = await _controller.GetServiceQualityEventById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ServiceQualityEvent>(okResult.Value);
        }

        [Fact]
        public async Task GetServiceQualityEventById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetServiceQualityEventById(testId)).ReturnsAsync((ServiceQualityEvent)null);

            // Act
            var result = await _controller.GetServiceQualityEventById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ServiceQualityEvent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testServiceQualityEvent = new ServiceQualityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateServiceQualityEvent(It.IsAny<ServiceQualityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testServiceQualityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ServiceQualityEvent_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateServiceQualityEvent_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testServiceQualityEvent = new ServiceQualityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateServiceQualityEvent(It.IsAny<ServiceQualityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateServiceQualityEvent(testServiceQualityEvent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateServiceQualityEvent_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testServiceQualityEvent = new ServiceQualityEvent();
            _mockRepo.Setup(repo => repo.UpdateServiceQualityEvent(It.IsAny<ServiceQualityEvent>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateServiceQualityEvent(testServiceQualityEvent);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveServiceQualityEventForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testServiceQualityEvent = new ServiceQualityEvent();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveServiceQualityEventForm(It.IsAny<ServiceQualityEvent>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveServiceQualityEventForm(testServiceQualityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveServiceQualityEventForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveServiceQualityEventForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveServiceQualityEventForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testServiceQualityEvent = new ServiceQualityEvent();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveServiceQualityEventForm(It.IsAny<ServiceQualityEvent>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveServiceQualityEventForm(testServiceQualityEvent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

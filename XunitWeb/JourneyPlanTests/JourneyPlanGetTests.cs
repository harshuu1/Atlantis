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
    public class JourneyPlanControllerTests
    {
        private readonly Mock<IJourneyPlan> _mockRepo;
        private readonly Mock<JourneyPlanRule> _mockRule;
        private readonly JourneyPlanController _controller;

        public JourneyPlanControllerTests()
        {
            _mockRepo = new Mock<IJourneyPlan>();
            _mockRule = new Mock<JourneyPlanRule>();
            _controller = new JourneyPlanController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_JourneyPlan_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<JourneyPlan> { new JourneyPlan() };
            _mockRepo.Setup(repo => repo.GetAllJourneyPlan()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllJourneyPlan(), Times.Once);
        }

        [Fact]
        public async Task GetAll_JourneyPlan_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllJourneyPlan()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetJourneyPlanById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedJourneyPlan = new JourneyPlan { ID = testId };
            _mockRepo.Setup(repo => repo.GetJourneyPlanById(testId)).ReturnsAsync(expectedJourneyPlan);

            // Act
            var result = await _controller.GetJourneyPlanById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedJourneyPlan, okResult.Value);
        }

        [Fact]
        public async Task GetJourneyPlanById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetJourneyPlanById(testId)).ReturnsAsync((JourneyPlan)null);

            // Act
            var result = await _controller.GetJourneyPlanById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_JourneyPlan_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newJourneyPlan = new JourneyPlan();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateJourneyPlan(newJourneyPlan)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newJourneyPlan);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_JourneyPlan_NullData_ReturnsBadRequest()
        {
            // Arrange
            JourneyPlan nullJourneyPlan = null;

            // Act
            var result = await _controller.Create(nullJourneyPlan);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("JourneyPlan data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveJourneyPlanForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var journeyplan = new JourneyPlan();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveJourneyPlanForm(journeyplan)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveJourneyPlanForm(journeyplan);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveJourneyPlanForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            JourneyPlan nullJourneyPlan = null;

            // Act
            var result = await _controller.SaveJourneyPlanForm(nullJourneyPlan);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveJourneyPlanForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var journeyplan = new JourneyPlan();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveJourneyPlanForm(journeyplan)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveJourneyPlanForm(journeyplan);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

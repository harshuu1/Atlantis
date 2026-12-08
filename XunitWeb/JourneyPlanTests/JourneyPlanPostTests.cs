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
    public class JourneyPlanPostTests
    {
        private readonly Mock<IJourneyPlan> _mockRepo;
        private readonly Mock<JourneyPlanRule> _mockRule;
        private readonly JourneyPlanController _controller;

        public JourneyPlanPostTests()
        {
            _mockRepo = new Mock<IJourneyPlan>();
            _mockRule = new Mock<JourneyPlanRule>();
            _controller = new JourneyPlanController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_JourneyPlan_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<JourneyPlan> { new JourneyPlan() };
            _mockRepo.Setup(repo => repo.GetAllJourneyPlan()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<JourneyPlan>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetJourneyPlanById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testJourneyPlan = new JourneyPlan();
            _mockRepo.Setup(repo => repo.GetJourneyPlanById(testId)).ReturnsAsync(testJourneyPlan);

            // Act
            var result = await _controller.GetJourneyPlanById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<JourneyPlan>(okResult.Value);
        }

        [Fact]
        public async Task GetJourneyPlanById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetJourneyPlanById(testId)).ReturnsAsync((JourneyPlan)null);

            // Act
            var result = await _controller.GetJourneyPlanById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_JourneyPlan_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testJourneyPlan = new JourneyPlan();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateJourneyPlan(It.IsAny<JourneyPlan>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testJourneyPlan);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_JourneyPlan_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateJourneyPlan_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testJourneyPlan = new JourneyPlan();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateJourneyPlan(It.IsAny<JourneyPlan>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateJourneyPlan(testJourneyPlan);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateJourneyPlan_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testJourneyPlan = new JourneyPlan();
            _mockRepo.Setup(repo => repo.UpdateJourneyPlan(It.IsAny<JourneyPlan>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateJourneyPlan(testJourneyPlan);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveJourneyPlanForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testJourneyPlan = new JourneyPlan();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveJourneyPlanForm(It.IsAny<JourneyPlan>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveJourneyPlanForm(testJourneyPlan);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveJourneyPlanForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveJourneyPlanForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveJourneyPlanForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testJourneyPlan = new JourneyPlan();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveJourneyPlanForm(It.IsAny<JourneyPlan>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveJourneyPlanForm(testJourneyPlan);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

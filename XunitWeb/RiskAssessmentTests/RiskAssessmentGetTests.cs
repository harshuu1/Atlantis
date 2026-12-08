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
    public class RiskAssessmentControllerTests
    {
        private readonly Mock<IRiskAssessment> _mockRepo;
        private readonly Mock<RiskAssessmentRule> _mockRule;
        private readonly RiskAssessmentController _controller;

        public RiskAssessmentControllerTests()
        {
            _mockRepo = new Mock<IRiskAssessment>();
            _mockRule = new Mock<RiskAssessmentRule>();
            _controller = new RiskAssessmentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_RiskAssessment_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<RiskAssessment> { new RiskAssessment() };
            _mockRepo.Setup(repo => repo.GetAllRiskAssessment()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllRiskAssessment(), Times.Once);
        }

        [Fact]
        public async Task GetAll_RiskAssessment_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllRiskAssessment()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetRiskAssessmentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedRiskAssessment = new RiskAssessment { ID = testId };
            _mockRepo.Setup(repo => repo.GetRiskAssessmentById(testId)).ReturnsAsync(expectedRiskAssessment);

            // Act
            var result = await _controller.GetRiskAssessmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedRiskAssessment, okResult.Value);
        }

        [Fact]
        public async Task GetRiskAssessmentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRiskAssessmentById(testId)).ReturnsAsync((RiskAssessment)null);

            // Act
            var result = await _controller.GetRiskAssessmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_RiskAssessment_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newRiskAssessment = new RiskAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateRiskAssessment(newRiskAssessment)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newRiskAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_RiskAssessment_NullData_ReturnsBadRequest()
        {
            // Arrange
            RiskAssessment nullRiskAssessment = null;

            // Act
            var result = await _controller.Create(nullRiskAssessment);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("RiskAssessment data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveRiskAssessmentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var riskassessment = new RiskAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRiskAssessmentForm(riskassessment)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRiskAssessmentForm(riskassessment);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRiskAssessmentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            RiskAssessment nullRiskAssessment = null;

            // Act
            var result = await _controller.SaveRiskAssessmentForm(nullRiskAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveRiskAssessmentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var riskassessment = new RiskAssessment();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveRiskAssessmentForm(riskassessment)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRiskAssessmentForm(riskassessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

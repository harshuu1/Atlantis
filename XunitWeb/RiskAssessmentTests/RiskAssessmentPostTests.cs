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
    public class RiskAssessmentPostTests
    {
        private readonly Mock<IRiskAssessment> _mockRepo;
        private readonly Mock<RiskAssessmentRule> _mockRule;
        private readonly RiskAssessmentController _controller;

        public RiskAssessmentPostTests()
        {
            _mockRepo = new Mock<IRiskAssessment>();
            _mockRule = new Mock<RiskAssessmentRule>();
            _controller = new RiskAssessmentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_RiskAssessment_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<RiskAssessment> { new RiskAssessment() };
            _mockRepo.Setup(repo => repo.GetAllRiskAssessment()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<RiskAssessment>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetRiskAssessmentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testRiskAssessment = new RiskAssessment();
            _mockRepo.Setup(repo => repo.GetRiskAssessmentById(testId)).ReturnsAsync(testRiskAssessment);

            // Act
            var result = await _controller.GetRiskAssessmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<RiskAssessment>(okResult.Value);
        }

        [Fact]
        public async Task GetRiskAssessmentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRiskAssessmentById(testId)).ReturnsAsync((RiskAssessment)null);

            // Act
            var result = await _controller.GetRiskAssessmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_RiskAssessment_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRiskAssessment = new RiskAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateRiskAssessment(It.IsAny<RiskAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testRiskAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_RiskAssessment_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateRiskAssessment_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRiskAssessment = new RiskAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateRiskAssessment(It.IsAny<RiskAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateRiskAssessment(testRiskAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateRiskAssessment_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testRiskAssessment = new RiskAssessment();
            _mockRepo.Setup(repo => repo.UpdateRiskAssessment(It.IsAny<RiskAssessment>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateRiskAssessment(testRiskAssessment);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveRiskAssessmentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testRiskAssessment = new RiskAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRiskAssessmentForm(It.IsAny<RiskAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRiskAssessmentForm(testRiskAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRiskAssessmentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveRiskAssessmentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveRiskAssessmentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testRiskAssessment = new RiskAssessment();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveRiskAssessmentForm(It.IsAny<RiskAssessment>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRiskAssessmentForm(testRiskAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

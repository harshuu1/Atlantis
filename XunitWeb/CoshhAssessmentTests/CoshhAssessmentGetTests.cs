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
    public class CoshhAssessmentControllerTests
    {
        private readonly Mock<ICoshhAssessment> _mockRepo;
        private readonly Mock<CoshhAssessmentRule> _mockRule;
        private readonly CoshhAssessmentController _controller;

        public CoshhAssessmentControllerTests()
        {
            _mockRepo = new Mock<ICoshhAssessment>();
            _mockRule = new Mock<CoshhAssessmentRule>();
            _controller = new CoshhAssessmentController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_CoshhAssessment_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<CoshhAssessment> { new CoshhAssessment() };
            _mockRepo.Setup(repo => repo.GetAllCoshhAssessment()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCoshhAssessment(), Times.Once);
        }

        [Fact]
        public async Task GetAll_CoshhAssessment_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCoshhAssessment()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCoshhAssessmentById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCoshhAssessment = new CoshhAssessment { ID = testId };
            _mockRepo.Setup(repo => repo.GetCoshhAssessmentById(testId)).ReturnsAsync(expectedCoshhAssessment);

            // Act
            var result = await _controller.GetCoshhAssessmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCoshhAssessment, okResult.Value);
        }

        [Fact]
        public async Task GetCoshhAssessmentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCoshhAssessmentById(testId)).ReturnsAsync((CoshhAssessment)null);

            // Act
            var result = await _controller.GetCoshhAssessmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_CoshhAssessment_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCoshhAssessment = new CoshhAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCoshhAssessment(newCoshhAssessment)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCoshhAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_CoshhAssessment_NullData_ReturnsBadRequest()
        {
            // Arrange
            CoshhAssessment nullCoshhAssessment = null;

            // Act
            var result = await _controller.Create(nullCoshhAssessment);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("CoshhAssessment data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCoshhAssessmentForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var coshhassessment = new CoshhAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCoshhAssessmentForm(coshhassessment)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCoshhAssessmentForm(coshhassessment);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCoshhAssessmentForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            CoshhAssessment nullCoshhAssessment = null;

            // Act
            var result = await _controller.SaveCoshhAssessmentForm(nullCoshhAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCoshhAssessmentForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var coshhassessment = new CoshhAssessment();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCoshhAssessmentForm(coshhassessment)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCoshhAssessmentForm(coshhassessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

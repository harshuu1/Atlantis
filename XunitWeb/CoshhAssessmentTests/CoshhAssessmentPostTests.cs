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
    public class CoshhAssessmentPostTests
    {
        private readonly Mock<ICoshhAssessment> _mockRepo;
        private readonly Mock<CoshhAssessmentRule> _mockRule;
        private readonly CoshhAssessmentController _controller;

        public CoshhAssessmentPostTests()
        {
            _mockRepo = new Mock<ICoshhAssessment>();
            _mockRule = new Mock<CoshhAssessmentRule>();
            _controller = new CoshhAssessmentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_CoshhAssessment_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<CoshhAssessment> { new CoshhAssessment() };
            _mockRepo.Setup(repo => repo.GetAllCoshhAssessment()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<CoshhAssessment>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCoshhAssessmentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCoshhAssessment = new CoshhAssessment();
            _mockRepo.Setup(repo => repo.GetCoshhAssessmentById(testId)).ReturnsAsync(testCoshhAssessment);

            // Act
            var result = await _controller.GetCoshhAssessmentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<CoshhAssessment>(okResult.Value);
        }

        [Fact]
        public async Task GetCoshhAssessmentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCoshhAssessmentById(testId)).ReturnsAsync((CoshhAssessment)null);

            // Act
            var result = await _controller.GetCoshhAssessmentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_CoshhAssessment_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCoshhAssessment = new CoshhAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCoshhAssessment(It.IsAny<CoshhAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCoshhAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_CoshhAssessment_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCoshhAssessment_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCoshhAssessment = new CoshhAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCoshhAssessment(It.IsAny<CoshhAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCoshhAssessment(testCoshhAssessment);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCoshhAssessment_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCoshhAssessment = new CoshhAssessment();
            _mockRepo.Setup(repo => repo.UpdateCoshhAssessment(It.IsAny<CoshhAssessment>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCoshhAssessment(testCoshhAssessment);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCoshhAssessmentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCoshhAssessment = new CoshhAssessment();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCoshhAssessmentForm(It.IsAny<CoshhAssessment>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCoshhAssessmentForm(testCoshhAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCoshhAssessmentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCoshhAssessmentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCoshhAssessmentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCoshhAssessment = new CoshhAssessment();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCoshhAssessmentForm(It.IsAny<CoshhAssessment>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCoshhAssessmentForm(testCoshhAssessment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

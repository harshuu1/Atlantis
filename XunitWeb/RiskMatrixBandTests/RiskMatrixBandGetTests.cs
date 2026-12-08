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
    public class RiskMatrixBandControllerTests
    {
        private readonly Mock<IRiskMatrixBand> _mockRepo;
        private readonly Mock<RiskMatrixBandRule> _mockRule;
        private readonly RiskMatrixBandController _controller;

        public RiskMatrixBandControllerTests()
        {
            _mockRepo = new Mock<IRiskMatrixBand>();
            _mockRule = new Mock<RiskMatrixBandRule>();
            _controller = new RiskMatrixBandController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_RiskMatrixBand_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<RiskMatrixBand> { new RiskMatrixBand() };
            _mockRepo.Setup(repo => repo.GetAllRiskMatrixBand()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllRiskMatrixBand(), Times.Once);
        }

        [Fact]
        public async Task GetAll_RiskMatrixBand_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllRiskMatrixBand()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetRiskMatrixBandById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedRiskMatrixBand = new RiskMatrixBand { ID = testId };
            _mockRepo.Setup(repo => repo.GetRiskMatrixBandById(testId)).ReturnsAsync(expectedRiskMatrixBand);

            // Act
            var result = await _controller.GetRiskMatrixBandById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedRiskMatrixBand, okResult.Value);
        }

        [Fact]
        public async Task GetRiskMatrixBandById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRiskMatrixBandById(testId)).ReturnsAsync((RiskMatrixBand)null);

            // Act
            var result = await _controller.GetRiskMatrixBandById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_RiskMatrixBand_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newRiskMatrixBand = new RiskMatrixBand();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateRiskMatrixBand(newRiskMatrixBand)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newRiskMatrixBand);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_RiskMatrixBand_NullData_ReturnsBadRequest()
        {
            // Arrange
            RiskMatrixBand nullRiskMatrixBand = null;

            // Act
            var result = await _controller.Create(nullRiskMatrixBand);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("RiskMatrixBand data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveRiskMatrixBandForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var riskmatrixband = new RiskMatrixBand();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRiskMatrixBandForm(riskmatrixband)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRiskMatrixBandForm(riskmatrixband);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRiskMatrixBandForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            RiskMatrixBand nullRiskMatrixBand = null;

            // Act
            var result = await _controller.SaveRiskMatrixBandForm(nullRiskMatrixBand);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveRiskMatrixBandForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var riskmatrixband = new RiskMatrixBand();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveRiskMatrixBandForm(riskmatrixband)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRiskMatrixBandForm(riskmatrixband);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

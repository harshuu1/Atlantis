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
    public class RiskMatrixBandPostTests
    {
        private readonly Mock<IRiskMatrixBand> _mockRepo;
        private readonly Mock<RiskMatrixBandRule> _mockRule;
        private readonly RiskMatrixBandController _controller;

        public RiskMatrixBandPostTests()
        {
            _mockRepo = new Mock<IRiskMatrixBand>();
            _mockRule = new Mock<RiskMatrixBandRule>();
            _controller = new RiskMatrixBandController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_RiskMatrixBand_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<RiskMatrixBand> { new RiskMatrixBand() };
            _mockRepo.Setup(repo => repo.GetAllRiskMatrixBand()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<RiskMatrixBand>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetRiskMatrixBandById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testRiskMatrixBand = new RiskMatrixBand();
            _mockRepo.Setup(repo => repo.GetRiskMatrixBandById(testId)).ReturnsAsync(testRiskMatrixBand);

            // Act
            var result = await _controller.GetRiskMatrixBandById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<RiskMatrixBand>(okResult.Value);
        }

        [Fact]
        public async Task GetRiskMatrixBandById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetRiskMatrixBandById(testId)).ReturnsAsync((RiskMatrixBand)null);

            // Act
            var result = await _controller.GetRiskMatrixBandById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_RiskMatrixBand_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRiskMatrixBand = new RiskMatrixBand();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateRiskMatrixBand(It.IsAny<RiskMatrixBand>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testRiskMatrixBand);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_RiskMatrixBand_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateRiskMatrixBand_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testRiskMatrixBand = new RiskMatrixBand();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateRiskMatrixBand(It.IsAny<RiskMatrixBand>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateRiskMatrixBand(testRiskMatrixBand);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateRiskMatrixBand_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testRiskMatrixBand = new RiskMatrixBand();
            _mockRepo.Setup(repo => repo.UpdateRiskMatrixBand(It.IsAny<RiskMatrixBand>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateRiskMatrixBand(testRiskMatrixBand);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveRiskMatrixBandForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testRiskMatrixBand = new RiskMatrixBand();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveRiskMatrixBandForm(It.IsAny<RiskMatrixBand>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveRiskMatrixBandForm(testRiskMatrixBand);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveRiskMatrixBandForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveRiskMatrixBandForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveRiskMatrixBandForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testRiskMatrixBand = new RiskMatrixBand();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveRiskMatrixBandForm(It.IsAny<RiskMatrixBand>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveRiskMatrixBandForm(testRiskMatrixBand);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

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
    public class HseInvestigationPostTests
    {
        private readonly Mock<IHseInvestigation> _mockRepo;
        private readonly Mock<HseInvestigationRule> _mockRule;
        private readonly HseInvestigationController _controller;

        public HseInvestigationPostTests()
        {
            _mockRepo = new Mock<IHseInvestigation>();
            _mockRule = new Mock<HseInvestigationRule>();
            _controller = new HseInvestigationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HseInvestigation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HseInvestigation> { new HseInvestigation() };
            _mockRepo.Setup(repo => repo.GetAllHseInvestigation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HseInvestigation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHseInvestigationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHseInvestigation = new HseInvestigation();
            _mockRepo.Setup(repo => repo.GetHseInvestigationById(testId)).ReturnsAsync(testHseInvestigation);

            // Act
            var result = await _controller.GetHseInvestigationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HseInvestigation>(okResult.Value);
        }

        [Fact]
        public async Task GetHseInvestigationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseInvestigationById(testId)).ReturnsAsync((HseInvestigation)null);

            // Act
            var result = await _controller.GetHseInvestigationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HseInvestigation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseInvestigation = new HseInvestigation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHseInvestigation(It.IsAny<HseInvestigation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHseInvestigation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HseInvestigation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHseInvestigation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseInvestigation = new HseInvestigation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHseInvestigation(It.IsAny<HseInvestigation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHseInvestigation(testHseInvestigation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHseInvestigation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHseInvestigation = new HseInvestigation();
            _mockRepo.Setup(repo => repo.UpdateHseInvestigation(It.IsAny<HseInvestigation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHseInvestigation(testHseInvestigation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHseInvestigationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHseInvestigation = new HseInvestigation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseInvestigationForm(It.IsAny<HseInvestigation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseInvestigationForm(testHseInvestigation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseInvestigationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHseInvestigationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHseInvestigationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHseInvestigation = new HseInvestigation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHseInvestigationForm(It.IsAny<HseInvestigation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseInvestigationForm(testHseInvestigation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

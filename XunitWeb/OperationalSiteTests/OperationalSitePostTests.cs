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
    public class OperationalSitePostTests
    {
        private readonly Mock<IOperationalSite> _mockRepo;
        private readonly Mock<OperationalSiteRule> _mockRule;
        private readonly OperationalSiteController _controller;

        public OperationalSitePostTests()
        {
            _mockRepo = new Mock<IOperationalSite>();
            _mockRule = new Mock<OperationalSiteRule>();
            _controller = new OperationalSiteController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_OperationalSite_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<OperationalSite> { new OperationalSite() };
            _mockRepo.Setup(repo => repo.GetAllOperationalSite()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<OperationalSite>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetOperationalSiteById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testOperationalSite = new OperationalSite();
            _mockRepo.Setup(repo => repo.GetOperationalSiteById(testId)).ReturnsAsync(testOperationalSite);

            // Act
            var result = await _controller.GetOperationalSiteById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<OperationalSite>(okResult.Value);
        }

        [Fact]
        public async Task GetOperationalSiteById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetOperationalSiteById(testId)).ReturnsAsync((OperationalSite)null);

            // Act
            var result = await _controller.GetOperationalSiteById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_OperationalSite_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testOperationalSite = new OperationalSite();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateOperationalSite(It.IsAny<OperationalSite>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testOperationalSite);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_OperationalSite_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateOperationalSite_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testOperationalSite = new OperationalSite();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateOperationalSite(It.IsAny<OperationalSite>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateOperationalSite(testOperationalSite);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateOperationalSite_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testOperationalSite = new OperationalSite();
            _mockRepo.Setup(repo => repo.UpdateOperationalSite(It.IsAny<OperationalSite>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateOperationalSite(testOperationalSite);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveOperationalSiteForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testOperationalSite = new OperationalSite();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveOperationalSiteForm(It.IsAny<OperationalSite>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveOperationalSiteForm(testOperationalSite);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveOperationalSiteForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveOperationalSiteForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveOperationalSiteForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testOperationalSite = new OperationalSite();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveOperationalSiteForm(It.IsAny<OperationalSite>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveOperationalSiteForm(testOperationalSite);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

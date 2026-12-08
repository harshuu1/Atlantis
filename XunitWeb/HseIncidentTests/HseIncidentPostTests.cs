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
    public class HseIncidentPostTests
    {
        private readonly Mock<IHseIncident> _mockRepo;
        private readonly Mock<HseIncidentRule> _mockRule;
        private readonly HseIncidentController _controller;

        public HseIncidentPostTests()
        {
            _mockRepo = new Mock<IHseIncident>();
            _mockRule = new Mock<HseIncidentRule>();
            _controller = new HseIncidentController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_HseIncident_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<HseIncident> { new HseIncident() };
            _mockRepo.Setup(repo => repo.GetAllHseIncident()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<HseIncident>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetHseIncidentById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testHseIncident = new HseIncident();
            _mockRepo.Setup(repo => repo.GetHseIncidentById(testId)).ReturnsAsync(testHseIncident);

            // Act
            var result = await _controller.GetHseIncidentById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<HseIncident>(okResult.Value);
        }

        [Fact]
        public async Task GetHseIncidentById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetHseIncidentById(testId)).ReturnsAsync((HseIncident)null);

            // Act
            var result = await _controller.GetHseIncidentById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_HseIncident_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseIncident = new HseIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateHseIncident(It.IsAny<HseIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testHseIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_HseIncident_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateHseIncident_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testHseIncident = new HseIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateHseIncident(It.IsAny<HseIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateHseIncident(testHseIncident);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateHseIncident_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testHseIncident = new HseIncident();
            _mockRepo.Setup(repo => repo.UpdateHseIncident(It.IsAny<HseIncident>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateHseIncident(testHseIncident);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveHseIncidentForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testHseIncident = new HseIncident();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveHseIncidentForm(It.IsAny<HseIncident>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveHseIncidentForm(testHseIncident);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveHseIncidentForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveHseIncidentForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveHseIncidentForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testHseIncident = new HseIncident();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveHseIncidentForm(It.IsAny<HseIncident>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveHseIncidentForm(testHseIncident);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

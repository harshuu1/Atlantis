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
    public class CrewShiftPostTests
    {
        private readonly Mock<ICrewShift> _mockRepo;
        private readonly Mock<CrewShiftRule> _mockRule;
        private readonly CrewShiftController _controller;

        public CrewShiftPostTests()
        {
            _mockRepo = new Mock<ICrewShift>();
            _mockRule = new Mock<CrewShiftRule>();
            _controller = new CrewShiftController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_CrewShift_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<CrewShift> { new CrewShift() };
            _mockRepo.Setup(repo => repo.GetAllCrewShift()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<CrewShift>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCrewShiftById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCrewShift = new CrewShift();
            _mockRepo.Setup(repo => repo.GetCrewShiftById(testId)).ReturnsAsync(testCrewShift);

            // Act
            var result = await _controller.GetCrewShiftById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<CrewShift>(okResult.Value);
        }

        [Fact]
        public async Task GetCrewShiftById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCrewShiftById(testId)).ReturnsAsync((CrewShift)null);

            // Act
            var result = await _controller.GetCrewShiftById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_CrewShift_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCrewShift = new CrewShift();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCrewShift(It.IsAny<CrewShift>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCrewShift);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_CrewShift_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCrewShift_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCrewShift = new CrewShift();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCrewShift(It.IsAny<CrewShift>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCrewShift(testCrewShift);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCrewShift_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCrewShift = new CrewShift();
            _mockRepo.Setup(repo => repo.UpdateCrewShift(It.IsAny<CrewShift>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCrewShift(testCrewShift);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCrewShiftForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCrewShift = new CrewShift();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCrewShiftForm(It.IsAny<CrewShift>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCrewShiftForm(testCrewShift);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCrewShiftForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCrewShiftForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCrewShiftForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCrewShift = new CrewShift();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCrewShiftForm(It.IsAny<CrewShift>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCrewShiftForm(testCrewShift);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

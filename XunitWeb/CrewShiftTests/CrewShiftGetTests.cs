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
    public class CrewShiftControllerTests
    {
        private readonly Mock<ICrewShift> _mockRepo;
        private readonly Mock<CrewShiftRule> _mockRule;
        private readonly CrewShiftController _controller;

        public CrewShiftControllerTests()
        {
            _mockRepo = new Mock<ICrewShift>();
            _mockRule = new Mock<CrewShiftRule>();
            _controller = new CrewShiftController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_CrewShift_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<CrewShift> { new CrewShift() };
            _mockRepo.Setup(repo => repo.GetAllCrewShift()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCrewShift(), Times.Once);
        }

        [Fact]
        public async Task GetAll_CrewShift_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCrewShift()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCrewShiftById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCrewShift = new CrewShift { ID = testId };
            _mockRepo.Setup(repo => repo.GetCrewShiftById(testId)).ReturnsAsync(expectedCrewShift);

            // Act
            var result = await _controller.GetCrewShiftById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCrewShift, okResult.Value);
        }

        [Fact]
        public async Task GetCrewShiftById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCrewShiftById(testId)).ReturnsAsync((CrewShift)null);

            // Act
            var result = await _controller.GetCrewShiftById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_CrewShift_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCrewShift = new CrewShift();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCrewShift(newCrewShift)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCrewShift);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_CrewShift_NullData_ReturnsBadRequest()
        {
            // Arrange
            CrewShift nullCrewShift = null;

            // Act
            var result = await _controller.Create(nullCrewShift);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("CrewShift data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCrewShiftForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var crewshift = new CrewShift();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCrewShiftForm(crewshift)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCrewShiftForm(crewshift);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCrewShiftForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            CrewShift nullCrewShift = null;

            // Act
            var result = await _controller.SaveCrewShiftForm(nullCrewShift);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCrewShiftForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var crewshift = new CrewShift();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCrewShiftForm(crewshift)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCrewShiftForm(crewshift);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class TrainingCourseControllerTests
    {
        private readonly Mock<ITrainingCourse> _mockRepo;
        private readonly Mock<TrainingCourseRule> _mockRule;
        private readonly TrainingCourseController _controller;

        public TrainingCourseControllerTests()
        {
            _mockRepo = new Mock<ITrainingCourse>();
            _mockRule = new Mock<TrainingCourseRule>();
            _controller = new TrainingCourseController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_TrainingCourse_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<TrainingCourse> { new TrainingCourse() };
            _mockRepo.Setup(repo => repo.GetAllTrainingCourse()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllTrainingCourse(), Times.Once);
        }

        [Fact]
        public async Task GetAll_TrainingCourse_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllTrainingCourse()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetTrainingCourseById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedTrainingCourse = new TrainingCourse { ID = testId };
            _mockRepo.Setup(repo => repo.GetTrainingCourseById(testId)).ReturnsAsync(expectedTrainingCourse);

            // Act
            var result = await _controller.GetTrainingCourseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedTrainingCourse, okResult.Value);
        }

        [Fact]
        public async Task GetTrainingCourseById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingCourseById(testId)).ReturnsAsync((TrainingCourse)null);

            // Act
            var result = await _controller.GetTrainingCourseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_TrainingCourse_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newTrainingCourse = new TrainingCourse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateTrainingCourse(newTrainingCourse)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newTrainingCourse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_TrainingCourse_NullData_ReturnsBadRequest()
        {
            // Arrange
            TrainingCourse nullTrainingCourse = null;

            // Act
            var result = await _controller.Create(nullTrainingCourse);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TrainingCourse data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveTrainingCourseForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var trainingcourse = new TrainingCourse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingCourseForm(trainingcourse)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingCourseForm(trainingcourse);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingCourseForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            TrainingCourse nullTrainingCourse = null;

            // Act
            var result = await _controller.SaveTrainingCourseForm(nullTrainingCourse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveTrainingCourseForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var trainingcourse = new TrainingCourse();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingCourseForm(trainingcourse)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingCourseForm(trainingcourse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

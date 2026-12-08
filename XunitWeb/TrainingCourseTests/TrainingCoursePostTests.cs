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
    public class TrainingCoursePostTests
    {
        private readonly Mock<ITrainingCourse> _mockRepo;
        private readonly Mock<TrainingCourseRule> _mockRule;
        private readonly TrainingCourseController _controller;

        public TrainingCoursePostTests()
        {
            _mockRepo = new Mock<ITrainingCourse>();
            _mockRule = new Mock<TrainingCourseRule>();
            _controller = new TrainingCourseController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_TrainingCourse_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<TrainingCourse> { new TrainingCourse() };
            _mockRepo.Setup(repo => repo.GetAllTrainingCourse()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<TrainingCourse>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetTrainingCourseById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testTrainingCourse = new TrainingCourse();
            _mockRepo.Setup(repo => repo.GetTrainingCourseById(testId)).ReturnsAsync(testTrainingCourse);

            // Act
            var result = await _controller.GetTrainingCourseById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<TrainingCourse>(okResult.Value);
        }

        [Fact]
        public async Task GetTrainingCourseById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetTrainingCourseById(testId)).ReturnsAsync((TrainingCourse)null);

            // Act
            var result = await _controller.GetTrainingCourseById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_TrainingCourse_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingCourse = new TrainingCourse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateTrainingCourse(It.IsAny<TrainingCourse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testTrainingCourse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_TrainingCourse_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateTrainingCourse_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testTrainingCourse = new TrainingCourse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateTrainingCourse(It.IsAny<TrainingCourse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateTrainingCourse(testTrainingCourse);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateTrainingCourse_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testTrainingCourse = new TrainingCourse();
            _mockRepo.Setup(repo => repo.UpdateTrainingCourse(It.IsAny<TrainingCourse>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateTrainingCourse(testTrainingCourse);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveTrainingCourseForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testTrainingCourse = new TrainingCourse();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveTrainingCourseForm(It.IsAny<TrainingCourse>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveTrainingCourseForm(testTrainingCourse);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveTrainingCourseForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveTrainingCourseForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveTrainingCourseForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testTrainingCourse = new TrainingCourse();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveTrainingCourseForm(It.IsAny<TrainingCourse>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveTrainingCourseForm(testTrainingCourse);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

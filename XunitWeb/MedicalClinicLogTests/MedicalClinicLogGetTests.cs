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
    public class MedicalClinicLogControllerTests
    {
        private readonly Mock<IMedicalClinicLog> _mockRepo;
        private readonly Mock<MedicalClinicLogRule> _mockRule;
        private readonly MedicalClinicLogController _controller;

        public MedicalClinicLogControllerTests()
        {
            _mockRepo = new Mock<IMedicalClinicLog>();
            _mockRule = new Mock<MedicalClinicLogRule>();
            _controller = new MedicalClinicLogController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_MedicalClinicLog_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<MedicalClinicLog> { new MedicalClinicLog() };
            _mockRepo.Setup(repo => repo.GetAllMedicalClinicLog()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllMedicalClinicLog(), Times.Once);
        }

        [Fact]
        public async Task GetAll_MedicalClinicLog_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllMedicalClinicLog()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetMedicalClinicLogById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedMedicalClinicLog = new MedicalClinicLog { ID = testId };
            _mockRepo.Setup(repo => repo.GetMedicalClinicLogById(testId)).ReturnsAsync(expectedMedicalClinicLog);

            // Act
            var result = await _controller.GetMedicalClinicLogById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedMedicalClinicLog, okResult.Value);
        }

        [Fact]
        public async Task GetMedicalClinicLogById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMedicalClinicLogById(testId)).ReturnsAsync((MedicalClinicLog)null);

            // Act
            var result = await _controller.GetMedicalClinicLogById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_MedicalClinicLog_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newMedicalClinicLog = new MedicalClinicLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateMedicalClinicLog(newMedicalClinicLog)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newMedicalClinicLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_MedicalClinicLog_NullData_ReturnsBadRequest()
        {
            // Arrange
            MedicalClinicLog nullMedicalClinicLog = null;

            // Act
            var result = await _controller.Create(nullMedicalClinicLog);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("MedicalClinicLog data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveMedicalClinicLogForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var medicalcliniclog = new MedicalClinicLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMedicalClinicLogForm(medicalcliniclog)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMedicalClinicLogForm(medicalcliniclog);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMedicalClinicLogForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            MedicalClinicLog nullMedicalClinicLog = null;

            // Act
            var result = await _controller.SaveMedicalClinicLogForm(nullMedicalClinicLog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveMedicalClinicLogForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var medicalcliniclog = new MedicalClinicLog();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveMedicalClinicLogForm(medicalcliniclog)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMedicalClinicLogForm(medicalcliniclog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

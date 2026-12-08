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
    public class MedicalClinicLogPostTests
    {
        private readonly Mock<IMedicalClinicLog> _mockRepo;
        private readonly Mock<MedicalClinicLogRule> _mockRule;
        private readonly MedicalClinicLogController _controller;

        public MedicalClinicLogPostTests()
        {
            _mockRepo = new Mock<IMedicalClinicLog>();
            _mockRule = new Mock<MedicalClinicLogRule>();
            _controller = new MedicalClinicLogController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_MedicalClinicLog_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<MedicalClinicLog> { new MedicalClinicLog() };
            _mockRepo.Setup(repo => repo.GetAllMedicalClinicLog()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<MedicalClinicLog>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetMedicalClinicLogById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testMedicalClinicLog = new MedicalClinicLog();
            _mockRepo.Setup(repo => repo.GetMedicalClinicLogById(testId)).ReturnsAsync(testMedicalClinicLog);

            // Act
            var result = await _controller.GetMedicalClinicLogById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<MedicalClinicLog>(okResult.Value);
        }

        [Fact]
        public async Task GetMedicalClinicLogById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMedicalClinicLogById(testId)).ReturnsAsync((MedicalClinicLog)null);

            // Act
            var result = await _controller.GetMedicalClinicLogById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_MedicalClinicLog_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMedicalClinicLog = new MedicalClinicLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateMedicalClinicLog(It.IsAny<MedicalClinicLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testMedicalClinicLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_MedicalClinicLog_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateMedicalClinicLog_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMedicalClinicLog = new MedicalClinicLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateMedicalClinicLog(It.IsAny<MedicalClinicLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateMedicalClinicLog(testMedicalClinicLog);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateMedicalClinicLog_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testMedicalClinicLog = new MedicalClinicLog();
            _mockRepo.Setup(repo => repo.UpdateMedicalClinicLog(It.IsAny<MedicalClinicLog>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateMedicalClinicLog(testMedicalClinicLog);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveMedicalClinicLogForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testMedicalClinicLog = new MedicalClinicLog();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMedicalClinicLogForm(It.IsAny<MedicalClinicLog>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMedicalClinicLogForm(testMedicalClinicLog);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMedicalClinicLogForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveMedicalClinicLogForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveMedicalClinicLogForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testMedicalClinicLog = new MedicalClinicLog();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveMedicalClinicLogForm(It.IsAny<MedicalClinicLog>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMedicalClinicLogForm(testMedicalClinicLog);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

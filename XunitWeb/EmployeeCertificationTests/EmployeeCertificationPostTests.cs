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
    public class EmployeeCertificationPostTests
    {
        private readonly Mock<IEmployeeCertification> _mockRepo;
        private readonly Mock<EmployeeCertificationRule> _mockRule;
        private readonly EmployeeCertificationController _controller;

        public EmployeeCertificationPostTests()
        {
            _mockRepo = new Mock<IEmployeeCertification>();
            _mockRule = new Mock<EmployeeCertificationRule>();
            _controller = new EmployeeCertificationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_EmployeeCertification_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<EmployeeCertification> { new EmployeeCertification() };
            _mockRepo.Setup(repo => repo.GetAllEmployeeCertification()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<EmployeeCertification>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetEmployeeCertificationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testEmployeeCertification = new EmployeeCertification();
            _mockRepo.Setup(repo => repo.GetEmployeeCertificationById(testId)).ReturnsAsync(testEmployeeCertification);

            // Act
            var result = await _controller.GetEmployeeCertificationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<EmployeeCertification>(okResult.Value);
        }

        [Fact]
        public async Task GetEmployeeCertificationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeeCertificationById(testId)).ReturnsAsync((EmployeeCertification)null);

            // Act
            var result = await _controller.GetEmployeeCertificationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_EmployeeCertification_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployeeCertification = new EmployeeCertification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateEmployeeCertification(It.IsAny<EmployeeCertification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testEmployeeCertification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_EmployeeCertification_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateEmployeeCertification_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployeeCertification = new EmployeeCertification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateEmployeeCertification(It.IsAny<EmployeeCertification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateEmployeeCertification(testEmployeeCertification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateEmployeeCertification_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testEmployeeCertification = new EmployeeCertification();
            _mockRepo.Setup(repo => repo.UpdateEmployeeCertification(It.IsAny<EmployeeCertification>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateEmployeeCertification(testEmployeeCertification);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveEmployeeCertificationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testEmployeeCertification = new EmployeeCertification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeeCertificationForm(It.IsAny<EmployeeCertification>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeeCertificationForm(testEmployeeCertification);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeCertificationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveEmployeeCertificationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeCertificationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testEmployeeCertification = new EmployeeCertification();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeeCertificationForm(It.IsAny<EmployeeCertification>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeeCertificationForm(testEmployeeCertification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

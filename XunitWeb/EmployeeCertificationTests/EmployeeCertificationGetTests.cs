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
    public class EmployeeCertificationControllerTests
    {
        private readonly Mock<IEmployeeCertification> _mockRepo;
        private readonly Mock<EmployeeCertificationRule> _mockRule;
        private readonly EmployeeCertificationController _controller;

        public EmployeeCertificationControllerTests()
        {
            _mockRepo = new Mock<IEmployeeCertification>();
            _mockRule = new Mock<EmployeeCertificationRule>();
            _controller = new EmployeeCertificationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_EmployeeCertification_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<EmployeeCertification> { new EmployeeCertification() };
            _mockRepo.Setup(repo => repo.GetAllEmployeeCertification()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllEmployeeCertification(), Times.Once);
        }

        [Fact]
        public async Task GetAll_EmployeeCertification_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllEmployeeCertification()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetEmployeeCertificationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedEmployeeCertification = new EmployeeCertification { ID = testId };
            _mockRepo.Setup(repo => repo.GetEmployeeCertificationById(testId)).ReturnsAsync(expectedEmployeeCertification);

            // Act
            var result = await _controller.GetEmployeeCertificationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEmployeeCertification, okResult.Value);
        }

        [Fact]
        public async Task GetEmployeeCertificationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeeCertificationById(testId)).ReturnsAsync((EmployeeCertification)null);

            // Act
            var result = await _controller.GetEmployeeCertificationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_EmployeeCertification_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newEmployeeCertification = new EmployeeCertification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateEmployeeCertification(newEmployeeCertification)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newEmployeeCertification);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_EmployeeCertification_NullData_ReturnsBadRequest()
        {
            // Arrange
            EmployeeCertification nullEmployeeCertification = null;

            // Act
            var result = await _controller.Create(nullEmployeeCertification);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("EmployeeCertification data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveEmployeeCertificationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var employeecertification = new EmployeeCertification();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeeCertificationForm(employeecertification)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeeCertificationForm(employeecertification);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeCertificationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            EmployeeCertification nullEmployeeCertification = null;

            // Act
            var result = await _controller.SaveEmployeeCertificationForm(nullEmployeeCertification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeCertificationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var employeecertification = new EmployeeCertification();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeeCertificationForm(employeecertification)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeeCertificationForm(employeecertification);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

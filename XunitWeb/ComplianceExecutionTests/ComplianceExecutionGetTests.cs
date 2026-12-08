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
    public class ComplianceExecutionControllerTests
    {
        private readonly Mock<IComplianceExecution> _mockRepo;
        private readonly Mock<ComplianceExecutionRule> _mockRule;
        private readonly ComplianceExecutionController _controller;

        public ComplianceExecutionControllerTests()
        {
            _mockRepo = new Mock<IComplianceExecution>();
            _mockRule = new Mock<ComplianceExecutionRule>();
            _controller = new ComplianceExecutionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ComplianceExecution_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ComplianceExecution> { new ComplianceExecution() };
            _mockRepo.Setup(repo => repo.GetAllComplianceExecution()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllComplianceExecution(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ComplianceExecution_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllComplianceExecution()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetComplianceExecutionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedComplianceExecution = new ComplianceExecution { ID = testId };
            _mockRepo.Setup(repo => repo.GetComplianceExecutionById(testId)).ReturnsAsync(expectedComplianceExecution);

            // Act
            var result = await _controller.GetComplianceExecutionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedComplianceExecution, okResult.Value);
        }

        [Fact]
        public async Task GetComplianceExecutionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetComplianceExecutionById(testId)).ReturnsAsync((ComplianceExecution)null);

            // Act
            var result = await _controller.GetComplianceExecutionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ComplianceExecution_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newComplianceExecution = new ComplianceExecution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateComplianceExecution(newComplianceExecution)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newComplianceExecution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ComplianceExecution_NullData_ReturnsBadRequest()
        {
            // Arrange
            ComplianceExecution nullComplianceExecution = null;

            // Act
            var result = await _controller.Create(nullComplianceExecution);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ComplianceExecution data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveComplianceExecutionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var complianceexecution = new ComplianceExecution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveComplianceExecutionForm(complianceexecution)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveComplianceExecutionForm(complianceexecution);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveComplianceExecutionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ComplianceExecution nullComplianceExecution = null;

            // Act
            var result = await _controller.SaveComplianceExecutionForm(nullComplianceExecution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveComplianceExecutionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var complianceexecution = new ComplianceExecution();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveComplianceExecutionForm(complianceexecution)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveComplianceExecutionForm(complianceexecution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class ComplianceExecutionPostTests
    {
        private readonly Mock<IComplianceExecution> _mockRepo;
        private readonly Mock<ComplianceExecutionRule> _mockRule;
        private readonly ComplianceExecutionController _controller;

        public ComplianceExecutionPostTests()
        {
            _mockRepo = new Mock<IComplianceExecution>();
            _mockRule = new Mock<ComplianceExecutionRule>();
            _controller = new ComplianceExecutionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ComplianceExecution_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ComplianceExecution> { new ComplianceExecution() };
            _mockRepo.Setup(repo => repo.GetAllComplianceExecution()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ComplianceExecution>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetComplianceExecutionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testComplianceExecution = new ComplianceExecution();
            _mockRepo.Setup(repo => repo.GetComplianceExecutionById(testId)).ReturnsAsync(testComplianceExecution);

            // Act
            var result = await _controller.GetComplianceExecutionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ComplianceExecution>(okResult.Value);
        }

        [Fact]
        public async Task GetComplianceExecutionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetComplianceExecutionById(testId)).ReturnsAsync((ComplianceExecution)null);

            // Act
            var result = await _controller.GetComplianceExecutionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ComplianceExecution_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testComplianceExecution = new ComplianceExecution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateComplianceExecution(It.IsAny<ComplianceExecution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testComplianceExecution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ComplianceExecution_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateComplianceExecution_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testComplianceExecution = new ComplianceExecution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateComplianceExecution(It.IsAny<ComplianceExecution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateComplianceExecution(testComplianceExecution);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateComplianceExecution_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testComplianceExecution = new ComplianceExecution();
            _mockRepo.Setup(repo => repo.UpdateComplianceExecution(It.IsAny<ComplianceExecution>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateComplianceExecution(testComplianceExecution);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveComplianceExecutionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testComplianceExecution = new ComplianceExecution();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveComplianceExecutionForm(It.IsAny<ComplianceExecution>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveComplianceExecutionForm(testComplianceExecution);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveComplianceExecutionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveComplianceExecutionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveComplianceExecutionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testComplianceExecution = new ComplianceExecution();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveComplianceExecutionForm(It.IsAny<ComplianceExecution>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveComplianceExecutionForm(testComplianceExecution);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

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
    public class ComplianceTemplateControllerTests
    {
        private readonly Mock<IComplianceTemplate> _mockRepo;
        private readonly Mock<ComplianceTemplateRule> _mockRule;
        private readonly ComplianceTemplateController _controller;

        public ComplianceTemplateControllerTests()
        {
            _mockRepo = new Mock<IComplianceTemplate>();
            _mockRule = new Mock<ComplianceTemplateRule>();
            _controller = new ComplianceTemplateController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ComplianceTemplate_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ComplianceTemplate> { new ComplianceTemplate() };
            _mockRepo.Setup(repo => repo.GetAllComplianceTemplate()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllComplianceTemplate(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ComplianceTemplate_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllComplianceTemplate()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetComplianceTemplateById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedComplianceTemplate = new ComplianceTemplate { ID = testId };
            _mockRepo.Setup(repo => repo.GetComplianceTemplateById(testId)).ReturnsAsync(expectedComplianceTemplate);

            // Act
            var result = await _controller.GetComplianceTemplateById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedComplianceTemplate, okResult.Value);
        }

        [Fact]
        public async Task GetComplianceTemplateById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetComplianceTemplateById(testId)).ReturnsAsync((ComplianceTemplate)null);

            // Act
            var result = await _controller.GetComplianceTemplateById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ComplianceTemplate_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newComplianceTemplate = new ComplianceTemplate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateComplianceTemplate(newComplianceTemplate)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newComplianceTemplate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ComplianceTemplate_NullData_ReturnsBadRequest()
        {
            // Arrange
            ComplianceTemplate nullComplianceTemplate = null;

            // Act
            var result = await _controller.Create(nullComplianceTemplate);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ComplianceTemplate data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveComplianceTemplateForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var compliancetemplate = new ComplianceTemplate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveComplianceTemplateForm(compliancetemplate)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveComplianceTemplateForm(compliancetemplate);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveComplianceTemplateForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ComplianceTemplate nullComplianceTemplate = null;

            // Act
            var result = await _controller.SaveComplianceTemplateForm(nullComplianceTemplate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveComplianceTemplateForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var compliancetemplate = new ComplianceTemplate();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveComplianceTemplateForm(compliancetemplate)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveComplianceTemplateForm(compliancetemplate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

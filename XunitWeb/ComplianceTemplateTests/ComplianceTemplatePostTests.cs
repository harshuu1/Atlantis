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
    public class ComplianceTemplatePostTests
    {
        private readonly Mock<IComplianceTemplate> _mockRepo;
        private readonly Mock<ComplianceTemplateRule> _mockRule;
        private readonly ComplianceTemplateController _controller;

        public ComplianceTemplatePostTests()
        {
            _mockRepo = new Mock<IComplianceTemplate>();
            _mockRule = new Mock<ComplianceTemplateRule>();
            _controller = new ComplianceTemplateController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ComplianceTemplate_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ComplianceTemplate> { new ComplianceTemplate() };
            _mockRepo.Setup(repo => repo.GetAllComplianceTemplate()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ComplianceTemplate>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetComplianceTemplateById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testComplianceTemplate = new ComplianceTemplate();
            _mockRepo.Setup(repo => repo.GetComplianceTemplateById(testId)).ReturnsAsync(testComplianceTemplate);

            // Act
            var result = await _controller.GetComplianceTemplateById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ComplianceTemplate>(okResult.Value);
        }

        [Fact]
        public async Task GetComplianceTemplateById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetComplianceTemplateById(testId)).ReturnsAsync((ComplianceTemplate)null);

            // Act
            var result = await _controller.GetComplianceTemplateById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ComplianceTemplate_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testComplianceTemplate = new ComplianceTemplate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateComplianceTemplate(It.IsAny<ComplianceTemplate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testComplianceTemplate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ComplianceTemplate_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateComplianceTemplate_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testComplianceTemplate = new ComplianceTemplate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateComplianceTemplate(It.IsAny<ComplianceTemplate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateComplianceTemplate(testComplianceTemplate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateComplianceTemplate_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testComplianceTemplate = new ComplianceTemplate();
            _mockRepo.Setup(repo => repo.UpdateComplianceTemplate(It.IsAny<ComplianceTemplate>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateComplianceTemplate(testComplianceTemplate);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveComplianceTemplateForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testComplianceTemplate = new ComplianceTemplate();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveComplianceTemplateForm(It.IsAny<ComplianceTemplate>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveComplianceTemplateForm(testComplianceTemplate);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveComplianceTemplateForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveComplianceTemplateForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveComplianceTemplateForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testComplianceTemplate = new ComplianceTemplate();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveComplianceTemplateForm(It.IsAny<ComplianceTemplate>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveComplianceTemplateForm(testComplianceTemplate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

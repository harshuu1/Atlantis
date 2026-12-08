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
    public class CompanyEntityControllerTests
    {
        private readonly Mock<ICompanyEntity> _mockRepo;
        private readonly Mock<CompanyEntityRule> _mockRule;
        private readonly CompanyEntityController _controller;

        public CompanyEntityControllerTests()
        {
            _mockRepo = new Mock<ICompanyEntity>();
            _mockRule = new Mock<CompanyEntityRule>();
            _controller = new CompanyEntityController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_CompanyEntity_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<CompanyEntity> { new CompanyEntity() };
            _mockRepo.Setup(repo => repo.GetAllCompanyEntity()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllCompanyEntity(), Times.Once);
        }

        [Fact]
        public async Task GetAll_CompanyEntity_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllCompanyEntity()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetCompanyEntityById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedCompanyEntity = new CompanyEntity { ID = testId };
            _mockRepo.Setup(repo => repo.GetCompanyEntityById(testId)).ReturnsAsync(expectedCompanyEntity);

            // Act
            var result = await _controller.GetCompanyEntityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedCompanyEntity, okResult.Value);
        }

        [Fact]
        public async Task GetCompanyEntityById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCompanyEntityById(testId)).ReturnsAsync((CompanyEntity)null);

            // Act
            var result = await _controller.GetCompanyEntityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_CompanyEntity_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newCompanyEntity = new CompanyEntity();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateCompanyEntity(newCompanyEntity)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newCompanyEntity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_CompanyEntity_NullData_ReturnsBadRequest()
        {
            // Arrange
            CompanyEntity nullCompanyEntity = null;

            // Act
            var result = await _controller.Create(nullCompanyEntity);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("CompanyEntity data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveCompanyEntityForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var companyentity = new CompanyEntity();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCompanyEntityForm(companyentity)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCompanyEntityForm(companyentity);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCompanyEntityForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            CompanyEntity nullCompanyEntity = null;

            // Act
            var result = await _controller.SaveCompanyEntityForm(nullCompanyEntity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveCompanyEntityForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var companyentity = new CompanyEntity();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveCompanyEntityForm(companyentity)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCompanyEntityForm(companyentity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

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
    public class CompanyEntityPostTests
    {
        private readonly Mock<ICompanyEntity> _mockRepo;
        private readonly Mock<CompanyEntityRule> _mockRule;
        private readonly CompanyEntityController _controller;

        public CompanyEntityPostTests()
        {
            _mockRepo = new Mock<ICompanyEntity>();
            _mockRule = new Mock<CompanyEntityRule>();
            _controller = new CompanyEntityController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_CompanyEntity_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<CompanyEntity> { new CompanyEntity() };
            _mockRepo.Setup(repo => repo.GetAllCompanyEntity()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<CompanyEntity>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetCompanyEntityById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testCompanyEntity = new CompanyEntity();
            _mockRepo.Setup(repo => repo.GetCompanyEntityById(testId)).ReturnsAsync(testCompanyEntity);

            // Act
            var result = await _controller.GetCompanyEntityById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<CompanyEntity>(okResult.Value);
        }

        [Fact]
        public async Task GetCompanyEntityById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetCompanyEntityById(testId)).ReturnsAsync((CompanyEntity)null);

            // Act
            var result = await _controller.GetCompanyEntityById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_CompanyEntity_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCompanyEntity = new CompanyEntity();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateCompanyEntity(It.IsAny<CompanyEntity>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testCompanyEntity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_CompanyEntity_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateCompanyEntity_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testCompanyEntity = new CompanyEntity();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateCompanyEntity(It.IsAny<CompanyEntity>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateCompanyEntity(testCompanyEntity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateCompanyEntity_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testCompanyEntity = new CompanyEntity();
            _mockRepo.Setup(repo => repo.UpdateCompanyEntity(It.IsAny<CompanyEntity>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateCompanyEntity(testCompanyEntity);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveCompanyEntityForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testCompanyEntity = new CompanyEntity();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveCompanyEntityForm(It.IsAny<CompanyEntity>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveCompanyEntityForm(testCompanyEntity);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveCompanyEntityForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveCompanyEntityForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveCompanyEntityForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testCompanyEntity = new CompanyEntity();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveCompanyEntityForm(It.IsAny<CompanyEntity>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveCompanyEntityForm(testCompanyEntity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

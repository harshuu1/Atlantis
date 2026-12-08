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
    public class BusinessUnitControllerTests
    {
        private readonly Mock<IBusinessUnit> _mockRepo;
        private readonly Mock<BusinessUnitRule> _mockRule;
        private readonly BusinessUnitController _controller;

        public BusinessUnitControllerTests()
        {
            _mockRepo = new Mock<IBusinessUnit>();
            _mockRule = new Mock<BusinessUnitRule>();
            _controller = new BusinessUnitController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_BusinessUnit_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<BusinessUnit> { new BusinessUnit() };
            _mockRepo.Setup(repo => repo.GetAllBusinessUnit()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllBusinessUnit(), Times.Once);
        }

        [Fact]
        public async Task GetAll_BusinessUnit_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllBusinessUnit()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetBusinessUnitById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedBusinessUnit = new BusinessUnit { ID = testId };
            _mockRepo.Setup(repo => repo.GetBusinessUnitById(testId)).ReturnsAsync(expectedBusinessUnit);

            // Act
            var result = await _controller.GetBusinessUnitById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedBusinessUnit, okResult.Value);
        }

        [Fact]
        public async Task GetBusinessUnitById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetBusinessUnitById(testId)).ReturnsAsync((BusinessUnit)null);

            // Act
            var result = await _controller.GetBusinessUnitById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_BusinessUnit_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newBusinessUnit = new BusinessUnit();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateBusinessUnit(newBusinessUnit)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newBusinessUnit);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_BusinessUnit_NullData_ReturnsBadRequest()
        {
            // Arrange
            BusinessUnit nullBusinessUnit = null;

            // Act
            var result = await _controller.Create(nullBusinessUnit);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("BusinessUnit data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveBusinessUnitForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var businessunit = new BusinessUnit();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveBusinessUnitForm(businessunit)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveBusinessUnitForm(businessunit);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveBusinessUnitForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            BusinessUnit nullBusinessUnit = null;

            // Act
            var result = await _controller.SaveBusinessUnitForm(nullBusinessUnit);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveBusinessUnitForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var businessunit = new BusinessUnit();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveBusinessUnitForm(businessunit)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveBusinessUnitForm(businessunit);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

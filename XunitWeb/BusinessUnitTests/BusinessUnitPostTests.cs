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
    public class BusinessUnitPostTests
    {
        private readonly Mock<IBusinessUnit> _mockRepo;
        private readonly Mock<BusinessUnitRule> _mockRule;
        private readonly BusinessUnitController _controller;

        public BusinessUnitPostTests()
        {
            _mockRepo = new Mock<IBusinessUnit>();
            _mockRule = new Mock<BusinessUnitRule>();
            _controller = new BusinessUnitController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_BusinessUnit_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<BusinessUnit> { new BusinessUnit() };
            _mockRepo.Setup(repo => repo.GetAllBusinessUnit()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<BusinessUnit>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetBusinessUnitById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testBusinessUnit = new BusinessUnit();
            _mockRepo.Setup(repo => repo.GetBusinessUnitById(testId)).ReturnsAsync(testBusinessUnit);

            // Act
            var result = await _controller.GetBusinessUnitById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<BusinessUnit>(okResult.Value);
        }

        [Fact]
        public async Task GetBusinessUnitById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetBusinessUnitById(testId)).ReturnsAsync((BusinessUnit)null);

            // Act
            var result = await _controller.GetBusinessUnitById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_BusinessUnit_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testBusinessUnit = new BusinessUnit();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateBusinessUnit(It.IsAny<BusinessUnit>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testBusinessUnit);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_BusinessUnit_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateBusinessUnit_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testBusinessUnit = new BusinessUnit();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateBusinessUnit(It.IsAny<BusinessUnit>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateBusinessUnit(testBusinessUnit);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateBusinessUnit_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testBusinessUnit = new BusinessUnit();
            _mockRepo.Setup(repo => repo.UpdateBusinessUnit(It.IsAny<BusinessUnit>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateBusinessUnit(testBusinessUnit);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveBusinessUnitForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testBusinessUnit = new BusinessUnit();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveBusinessUnitForm(It.IsAny<BusinessUnit>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveBusinessUnitForm(testBusinessUnit);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveBusinessUnitForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveBusinessUnitForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveBusinessUnitForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testBusinessUnit = new BusinessUnit();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveBusinessUnitForm(It.IsAny<BusinessUnit>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveBusinessUnitForm(testBusinessUnit);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

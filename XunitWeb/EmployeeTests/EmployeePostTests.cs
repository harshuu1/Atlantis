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
    public class EmployeePostTests
    {
        private readonly Mock<IEmployee> _mockRepo;
        private readonly Mock<EmployeeRule> _mockRule;
        private readonly EmployeeController _controller;

        public EmployeePostTests()
        {
            _mockRepo = new Mock<IEmployee>();
            _mockRule = new Mock<EmployeeRule>();
            _controller = new EmployeeController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_Employee_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<Employee> { new Employee() };
            _mockRepo.Setup(repo => repo.GetAllEmployee()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<Employee>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetEmployeeById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testEmployee = new Employee();
            _mockRepo.Setup(repo => repo.GetEmployeeById(testId)).ReturnsAsync(testEmployee);

            // Act
            var result = await _controller.GetEmployeeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<Employee>(okResult.Value);
        }

        [Fact]
        public async Task GetEmployeeById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeeById(testId)).ReturnsAsync((Employee)null);

            // Act
            var result = await _controller.GetEmployeeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_Employee_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployee = new Employee();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateEmployee(It.IsAny<Employee>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testEmployee);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_Employee_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateEmployee_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testEmployee = new Employee();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateEmployee(It.IsAny<Employee>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateEmployee(testEmployee);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateEmployee_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testEmployee = new Employee();
            _mockRepo.Setup(repo => repo.UpdateEmployee(It.IsAny<Employee>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateEmployee(testEmployee);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveEmployeeMasterForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testEmployee = new Employee();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeeMasterForm(It.IsAny<Employee>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeeMasterForm(testEmployee);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeMasterForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveEmployeeMasterForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeMasterForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testEmployee = new Employee();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeeMasterForm(It.IsAny<Employee>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeeMasterForm(testEmployee);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

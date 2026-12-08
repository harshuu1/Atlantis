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
    public class EmployeeControllerTests
    {
        private readonly Mock<IEmployee> _mockRepo;
        private readonly Mock<EmployeeRule> _mockRule;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            _mockRepo = new Mock<IEmployee>();
            _mockRule = new Mock<EmployeeRule>();
            _controller = new EmployeeController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_Employee_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<Employee> { new Employee() };
            _mockRepo.Setup(repo => repo.GetAllEmployee()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllEmployee(), Times.Once);
        }

        [Fact]
        public async Task GetAll_Employee_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllEmployee()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetEmployeeById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedEmployee = new Employee { ID = testId };
            _mockRepo.Setup(repo => repo.GetEmployeeById(testId)).ReturnsAsync(expectedEmployee);

            // Act
            var result = await _controller.GetEmployeeById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedEmployee, okResult.Value);
        }

        [Fact]
        public async Task GetEmployeeById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetEmployeeById(testId)).ReturnsAsync((Employee)null);

            // Act
            var result = await _controller.GetEmployeeById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_Employee_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newEmployee = new Employee();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateEmployee(newEmployee)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newEmployee);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_Employee_NullData_ReturnsBadRequest()
        {
            // Arrange
            Employee nullEmployee = null;

            // Act
            var result = await _controller.Create(nullEmployee);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Employee data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveEmployeeMasterForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var employee = new Employee();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveEmployeeMasterForm(employee)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveEmployeeMasterForm(employee);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeMasterForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            Employee nullEmployee = null;

            // Act
            var result = await _controller.SaveEmployeeMasterForm(nullEmployee);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveEmployeeMasterForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var employee = new Employee();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveEmployeeMasterForm(employee)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveEmployeeMasterForm(employee);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

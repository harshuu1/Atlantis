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
    public class ContractorFirmControllerTests
    {
        private readonly Mock<IContractorFirm> _mockRepo;
        private readonly Mock<ContractorFirmRule> _mockRule;
        private readonly ContractorFirmController _controller;

        public ContractorFirmControllerTests()
        {
            _mockRepo = new Mock<IContractorFirm>();
            _mockRule = new Mock<ContractorFirmRule>();
            _controller = new ContractorFirmController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ContractorFirm_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ContractorFirm> { new ContractorFirm() };
            _mockRepo.Setup(repo => repo.GetAllContractorFirm()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllContractorFirm(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ContractorFirm_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllContractorFirm()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetContractorFirmById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedContractorFirm = new ContractorFirm { ID = testId };
            _mockRepo.Setup(repo => repo.GetContractorFirmById(testId)).ReturnsAsync(expectedContractorFirm);

            // Act
            var result = await _controller.GetContractorFirmById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedContractorFirm, okResult.Value);
        }

        [Fact]
        public async Task GetContractorFirmById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetContractorFirmById(testId)).ReturnsAsync((ContractorFirm)null);

            // Act
            var result = await _controller.GetContractorFirmById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ContractorFirm_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newContractorFirm = new ContractorFirm();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateContractorFirm(newContractorFirm)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newContractorFirm);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ContractorFirm_NullData_ReturnsBadRequest()
        {
            // Arrange
            ContractorFirm nullContractorFirm = null;

            // Act
            var result = await _controller.Create(nullContractorFirm);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ContractorFirm data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveContractorFirmForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var contractorfirm = new ContractorFirm();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveContractorFirmForm(contractorfirm)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveContractorFirmForm(contractorfirm);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveContractorFirmForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ContractorFirm nullContractorFirm = null;

            // Act
            var result = await _controller.SaveContractorFirmForm(nullContractorFirm);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveContractorFirmForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var contractorfirm = new ContractorFirm();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveContractorFirmForm(contractorfirm)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveContractorFirmForm(contractorfirm);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

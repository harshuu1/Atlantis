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
    public class ContractorFirmPostTests
    {
        private readonly Mock<IContractorFirm> _mockRepo;
        private readonly Mock<ContractorFirmRule> _mockRule;
        private readonly ContractorFirmController _controller;

        public ContractorFirmPostTests()
        {
            _mockRepo = new Mock<IContractorFirm>();
            _mockRule = new Mock<ContractorFirmRule>();
            _controller = new ContractorFirmController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ContractorFirm_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ContractorFirm> { new ContractorFirm() };
            _mockRepo.Setup(repo => repo.GetAllContractorFirm()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ContractorFirm>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetContractorFirmById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testContractorFirm = new ContractorFirm();
            _mockRepo.Setup(repo => repo.GetContractorFirmById(testId)).ReturnsAsync(testContractorFirm);

            // Act
            var result = await _controller.GetContractorFirmById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ContractorFirm>(okResult.Value);
        }

        [Fact]
        public async Task GetContractorFirmById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetContractorFirmById(testId)).ReturnsAsync((ContractorFirm)null);

            // Act
            var result = await _controller.GetContractorFirmById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ContractorFirm_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testContractorFirm = new ContractorFirm();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateContractorFirm(It.IsAny<ContractorFirm>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testContractorFirm);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ContractorFirm_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateContractorFirm_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testContractorFirm = new ContractorFirm();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateContractorFirm(It.IsAny<ContractorFirm>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateContractorFirm(testContractorFirm);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateContractorFirm_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testContractorFirm = new ContractorFirm();
            _mockRepo.Setup(repo => repo.UpdateContractorFirm(It.IsAny<ContractorFirm>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateContractorFirm(testContractorFirm);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveContractorFirmForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testContractorFirm = new ContractorFirm();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveContractorFirmForm(It.IsAny<ContractorFirm>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveContractorFirmForm(testContractorFirm);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveContractorFirmForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveContractorFirmForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveContractorFirmForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testContractorFirm = new ContractorFirm();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveContractorFirmForm(It.IsAny<ContractorFirm>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveContractorFirmForm(testContractorFirm);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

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
    public class AuthorityDelegationPostTests
    {
        private readonly Mock<IAuthorityDelegation> _mockRepo;
        private readonly Mock<AuthorityDelegationRule> _mockRule;
        private readonly AuthorityDelegationController _controller;

        public AuthorityDelegationPostTests()
        {
            _mockRepo = new Mock<IAuthorityDelegation>();
            _mockRule = new Mock<AuthorityDelegationRule>();
            _controller = new AuthorityDelegationController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_AuthorityDelegation_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<AuthorityDelegation> { new AuthorityDelegation() };
            _mockRepo.Setup(repo => repo.GetAllAuthorityDelegation()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<AuthorityDelegation>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetAuthorityDelegationById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testAuthorityDelegation = new AuthorityDelegation();
            _mockRepo.Setup(repo => repo.GetAuthorityDelegationById(testId)).ReturnsAsync(testAuthorityDelegation);

            // Act
            var result = await _controller.GetAuthorityDelegationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<AuthorityDelegation>(okResult.Value);
        }

        [Fact]
        public async Task GetAuthorityDelegationById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAuthorityDelegationById(testId)).ReturnsAsync((AuthorityDelegation)null);

            // Act
            var result = await _controller.GetAuthorityDelegationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_AuthorityDelegation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAuthorityDelegation = new AuthorityDelegation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateAuthorityDelegation(It.IsAny<AuthorityDelegation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testAuthorityDelegation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_AuthorityDelegation_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAuthorityDelegation_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testAuthorityDelegation = new AuthorityDelegation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateAuthorityDelegation(It.IsAny<AuthorityDelegation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateAuthorityDelegation(testAuthorityDelegation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateAuthorityDelegation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testAuthorityDelegation = new AuthorityDelegation();
            _mockRepo.Setup(repo => repo.UpdateAuthorityDelegation(It.IsAny<AuthorityDelegation>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateAuthorityDelegation(testAuthorityDelegation);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveAuthorityDelegationForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testAuthorityDelegation = new AuthorityDelegation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAuthorityDelegationForm(It.IsAny<AuthorityDelegation>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAuthorityDelegationForm(testAuthorityDelegation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAuthorityDelegationForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveAuthorityDelegationForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveAuthorityDelegationForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testAuthorityDelegation = new AuthorityDelegation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveAuthorityDelegationForm(It.IsAny<AuthorityDelegation>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAuthorityDelegationForm(testAuthorityDelegation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

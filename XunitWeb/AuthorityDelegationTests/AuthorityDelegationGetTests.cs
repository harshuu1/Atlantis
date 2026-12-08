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
    public class AuthorityDelegationControllerTests
    {
        private readonly Mock<IAuthorityDelegation> _mockRepo;
        private readonly Mock<AuthorityDelegationRule> _mockRule;
        private readonly AuthorityDelegationController _controller;

        public AuthorityDelegationControllerTests()
        {
            _mockRepo = new Mock<IAuthorityDelegation>();
            _mockRule = new Mock<AuthorityDelegationRule>();
            _controller = new AuthorityDelegationController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_AuthorityDelegation_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<AuthorityDelegation> { new AuthorityDelegation() };
            _mockRepo.Setup(repo => repo.GetAllAuthorityDelegation()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllAuthorityDelegation(), Times.Once);
        }

        [Fact]
        public async Task GetAll_AuthorityDelegation_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllAuthorityDelegation()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetAuthorityDelegationById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedAuthorityDelegation = new AuthorityDelegation { ID = testId };
            _mockRepo.Setup(repo => repo.GetAuthorityDelegationById(testId)).ReturnsAsync(expectedAuthorityDelegation);

            // Act
            var result = await _controller.GetAuthorityDelegationById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedAuthorityDelegation, okResult.Value);
        }

        [Fact]
        public async Task GetAuthorityDelegationById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetAuthorityDelegationById(testId)).ReturnsAsync((AuthorityDelegation)null);

            // Act
            var result = await _controller.GetAuthorityDelegationById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_AuthorityDelegation_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newAuthorityDelegation = new AuthorityDelegation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateAuthorityDelegation(newAuthorityDelegation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newAuthorityDelegation);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_AuthorityDelegation_NullData_ReturnsBadRequest()
        {
            // Arrange
            AuthorityDelegation nullAuthorityDelegation = null;

            // Act
            var result = await _controller.Create(nullAuthorityDelegation);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("AuthorityDelegation data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveAuthorityDelegationForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var authoritydelegation = new AuthorityDelegation();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveAuthorityDelegationForm(authoritydelegation)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveAuthorityDelegationForm(authoritydelegation);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveAuthorityDelegationForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            AuthorityDelegation nullAuthorityDelegation = null;

            // Act
            var result = await _controller.SaveAuthorityDelegationForm(nullAuthorityDelegation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveAuthorityDelegationForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var authoritydelegation = new AuthorityDelegation();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveAuthorityDelegationForm(authoritydelegation)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveAuthorityDelegationForm(authoritydelegation);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

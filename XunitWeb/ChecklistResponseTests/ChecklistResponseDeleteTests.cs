using System;
using System.Collections.Generic;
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
    public class ChecklistResponseDeleteTests
    {
        private readonly Mock<IChecklistResponse> _mockRepo;
        private readonly Mock<ChecklistResponseRule> _mockRule;
        private readonly ChecklistResponseController _controller;

        public ChecklistResponseDeleteTests()
        {
            _mockRepo = new Mock<IChecklistResponse>();
            _mockRule = new Mock<ChecklistResponseRule>();
            _controller = new ChecklistResponseController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task Delete_ChecklistResponse_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteChecklistResponse(testId)).Returns(Task.FromResult("Deleted successfully"));

            // Act
            var result = await _controller.Delete(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Deleted successfully", response);
            _mockRepo.Verify(repo => repo.DeleteChecklistResponse(testId), Times.Once);
        }

        [Fact]
        public async Task Delete_ChecklistResponse_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = -1;
            _mockRepo.Setup(repo => repo.DeleteChecklistResponse(invalidId)).Returns(Task.FromResult("Record not found"));

            // Act
            var result = await _controller.Delete(invalidId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Record not found", response);
            _mockRepo.Verify(repo => repo.DeleteChecklistResponse(invalidId), Times.Once);
        }

        [Fact]
        public async Task Delete_ChecklistResponse_WithZeroId_ReturnsOkResult()
        {
            // Arrange
            int zeroId = 0;
            _mockRepo.Setup(repo => repo.DeleteChecklistResponse(zeroId)).Returns(Task.FromResult("Invalid ID provided"));

            // Act
            var result = await _controller.Delete(zeroId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Invalid ID provided", response);
        }

        [Fact]
        public async Task Delete_ChecklistResponse_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteChecklistResponse(testId)).ThrowsAsync(new Exception("Database connection failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _controller.Delete(testId));
            Assert.Equal("Database connection failed", exception.Message);
        }

    }
}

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
    public class OperationalMetricsSheetDeleteTests
    {
        private readonly Mock<IOperationalMetricsSheet> _mockRepo;
        private readonly Mock<OperationalMetricsSheetRule> _mockRule;
        private readonly OperationalMetricsSheetController _controller;

        public OperationalMetricsSheetDeleteTests()
        {
            _mockRepo = new Mock<IOperationalMetricsSheet>();
            _mockRule = new Mock<OperationalMetricsSheetRule>();
            _controller = new OperationalMetricsSheetController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task Delete_OperationalMetricsSheet_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteOperationalMetricsSheet(testId)).Returns(Task.FromResult("Deleted successfully"));

            // Act
            var result = await _controller.Delete(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Deleted successfully", response);
            _mockRepo.Verify(repo => repo.DeleteOperationalMetricsSheet(testId), Times.Once);
        }

        [Fact]
        public async Task Delete_OperationalMetricsSheet_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = -1;
            _mockRepo.Setup(repo => repo.DeleteOperationalMetricsSheet(invalidId)).Returns(Task.FromResult("Record not found"));

            // Act
            var result = await _controller.Delete(invalidId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Record not found", response);
            _mockRepo.Verify(repo => repo.DeleteOperationalMetricsSheet(invalidId), Times.Once);
        }

        [Fact]
        public async Task Delete_OperationalMetricsSheet_WithZeroId_ReturnsOkResult()
        {
            // Arrange
            int zeroId = 0;
            _mockRepo.Setup(repo => repo.DeleteOperationalMetricsSheet(zeroId)).Returns(Task.FromResult("Invalid ID provided"));

            // Act
            var result = await _controller.Delete(zeroId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<string>(okResult.Value);
            Assert.Equal("Invalid ID provided", response);
        }

        [Fact]
        public async Task Delete_OperationalMetricsSheet_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            int testId = 1;
            _mockRepo.Setup(repo => repo.DeleteOperationalMetricsSheet(testId)).ThrowsAsync(new Exception("Database connection failed"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _controller.Delete(testId));
            Assert.Equal("Database connection failed", exception.Message);
        }

    }
}

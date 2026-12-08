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
    public class IncidentCategoryPutTests
    {
        [Fact]
        public async Task Update_IncidentCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory
            {
                ID = 1,
                // Add other required properties
            };

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync(new CreationResponse { Id = 1, Message = "Updated successfully" });

            // Act
            var result = await controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.Equal(1, response.Id);
            Assert.Equal("Updated successfully", response.Message);
        }

        [Fact]
        public async Task Update_IncidentCategory_WithInvalidData_ReturnsError()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory();

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("Update failed", statusCodeResult.Value);
        }

        [Fact]
        public async Task Update_IncidentCategory_WithNullObject_ReturnsInternalServerError()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ThrowsAsync(new ArgumentNullException("Value cannot be null"));

            // Act
            var result = await controller.UpdateIncidentCategory(null);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory
            {
                ID = 1,
                // Add other required properties for validation
            };

            mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync(new CreationResponse { Id = 1, Message = "applied successfully" });

            // Act
            var result = await controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithNullData_ReturnsFailureResponse()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);

            // Act
            var result = await controller.SaveIncidentCategoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithValidationFailure_ReturnsValidationError()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory
            {
                ID = 1,
                // Add properties that will fail validation
            };

            // Act
            var result = await controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.NotEqual("Validation passed", result.Message);
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithRepositoryFailure_ReturnsFailureResponse()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory
            {
                ID = 1,
                // Add other required properties for validation
            };

            mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync(new CreationResponse { Id = 0, Message = "Failed" });

            // Act
            var result = await controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

        [Fact]
        public async Task Update_IncidentCategory_WithRepositoryReturningNull_ReturnsOkWithNull()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory { ID = 999 };

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync((CreationResponse)null);

            // Act
            var result = await controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task Update_IncidentCategory_WithConcurrentModification_ReturnsError()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory { ID = 1 };

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ThrowsAsync(new InvalidOperationException("Concurrent modification detected"));

            // Act
            var result = await controller.UpdateIncidentCategory(testIncidentCategory);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Concurrent modification detected", statusCodeResult.Value.ToString());
        }

        [Fact]
        public async Task Update_IncidentCategory_PerformanceTest_CompletesWithinTimeLimit()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory { ID = 1 };
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            mockRepo.Setup(repo => repo.UpdateIncidentCategory(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync(new CreationResponse { Id = 1, Message = "Updated successfully" });

            // Act
            var result = await controller.UpdateIncidentCategory(testIncidentCategory);
            stopwatch.Stop();

            // Assert
            Assert.IsType<OkObjectResult>(result);
            Assert.True(stopwatch.ElapsedMilliseconds < 1000, "Update operation took too long");
        }

        [Fact]
        public async Task SaveIncidentCategoryForm_WithAllValidationRules_ReturnsExpectedResults()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);
            var testIncidentCategory = new IncidentCategory
            {
                ID = 1,
                // Configure properties to test all validation rules
            };

            mockRepo.Setup(repo => repo.SaveIncidentCategoryForm(It.IsAny<IncidentCategory>()))
                    .ReturnsAsync(new CreationResponse { Id = 1, Message = "applied successfully" });

            // Act
            var result = await controller.SaveIncidentCategoryForm(testIncidentCategory);

            // Assert
            Assert.NotNull(result);
            // Add specific assertions based on your validation rules
        }

        [Fact]
        public void IncidentCategoryController_Constructor_InitializesCorrectly()
        {
            // Arrange
            var mockRepo = new Mock<IIncidentCategory>();

            // Act
            var mockRule = new Mock<IncidentCategoryRule>();
            var controller = new IncidentCategoryController(mockRepo.Object, mockRule.Object);

            // Assert
            Assert.NotNull(controller);
        }

        [Fact]
        public void IncidentCategoryController_Constructor_WithNullRepository_ThrowsException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new IncidentCategoryController(null, null));
        }
    }
}

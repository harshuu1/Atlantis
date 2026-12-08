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
    public class MeetingCategoryPostTests
    {
        private readonly Mock<IMeetingCategory> _mockRepo;
        private readonly Mock<MeetingCategoryRule> _mockRule;
        private readonly MeetingCategoryController _controller;

        public MeetingCategoryPostTests()
        {
            _mockRepo = new Mock<IMeetingCategory>();
            _mockRule = new Mock<MeetingCategoryRule>();
            _controller = new MeetingCategoryController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_MeetingCategory_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<MeetingCategory> { new MeetingCategory() };
            _mockRepo.Setup(repo => repo.GetAllMeetingCategory()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<MeetingCategory>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetMeetingCategoryById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testMeetingCategory = new MeetingCategory();
            _mockRepo.Setup(repo => repo.GetMeetingCategoryById(testId)).ReturnsAsync(testMeetingCategory);

            // Act
            var result = await _controller.GetMeetingCategoryById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<MeetingCategory>(okResult.Value);
        }

        [Fact]
        public async Task GetMeetingCategoryById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetMeetingCategoryById(testId)).ReturnsAsync((MeetingCategory)null);

            // Act
            var result = await _controller.GetMeetingCategoryById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_MeetingCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMeetingCategory = new MeetingCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateMeetingCategory(It.IsAny<MeetingCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testMeetingCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_MeetingCategory_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateMeetingCategory_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testMeetingCategory = new MeetingCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateMeetingCategory(It.IsAny<MeetingCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateMeetingCategory(testMeetingCategory);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateMeetingCategory_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testMeetingCategory = new MeetingCategory();
            _mockRepo.Setup(repo => repo.UpdateMeetingCategory(It.IsAny<MeetingCategory>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateMeetingCategory(testMeetingCategory);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveMeetingCategoryForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testMeetingCategory = new MeetingCategory();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveMeetingCategoryForm(It.IsAny<MeetingCategory>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveMeetingCategoryForm(testMeetingCategory);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveMeetingCategoryForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveMeetingCategoryForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveMeetingCategoryForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testMeetingCategory = new MeetingCategory();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveMeetingCategoryForm(It.IsAny<MeetingCategory>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveMeetingCategoryForm(testMeetingCategory);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

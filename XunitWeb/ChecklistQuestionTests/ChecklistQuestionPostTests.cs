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
    public class ChecklistQuestionPostTests
    {
        private readonly Mock<IChecklistQuestion> _mockRepo;
        private readonly Mock<ChecklistQuestionRule> _mockRule;
        private readonly ChecklistQuestionController _controller;

        public ChecklistQuestionPostTests()
        {
            _mockRepo = new Mock<IChecklistQuestion>();
            _mockRule = new Mock<ChecklistQuestionRule>();
            _controller = new ChecklistQuestionController(_mockRepo.Object, _mockRule.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ChecklistQuestion_ReturnsOkResult()
        {
            // Arrange
            var testData = new List<ChecklistQuestion> { new ChecklistQuestion() };
            _mockRepo.Setup(repo => repo.GetAllChecklistQuestion()).ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<List<ChecklistQuestion>>(okResult.Value);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetChecklistQuestionById_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var testChecklistQuestion = new ChecklistQuestion();
            _mockRepo.Setup(repo => repo.GetChecklistQuestionById(testId)).ReturnsAsync(testChecklistQuestion);

            // Act
            var result = await _controller.GetChecklistQuestionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<ChecklistQuestion>(okResult.Value);
        }

        [Fact]
        public async Task GetChecklistQuestionById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChecklistQuestionById(testId)).ReturnsAsync((ChecklistQuestion)null);

            // Act
            var result = await _controller.GetChecklistQuestionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region GetChecklistQuestionByComplianceTemplateId Tests

        [Fact]
        public async Task GetChecklistQuestionByComplianceTemplateId_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var testData = new List<ChecklistQuestion> { new ChecklistQuestion() };
            var pagedResult = new PagedResult<ChecklistQuestion> { Data = testData, TotalCount = testData.Count };
            _mockRepo.Setup(repo => repo.GetChecklistQuestionByComplianceTemplateId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetChecklistQuestionByComplianceTemplateId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<PagedResult<ChecklistQuestion>>(okResult.Value);
            var returnValue = okResult.Value as PagedResult<ChecklistQuestion>;
            Assert.NotNull(returnValue);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetChecklistQuestionByComplianceTemplateId_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            int skip = 0;
            int take = 10;
            _mockRepo.Setup(repo => repo.GetChecklistQuestionByComplianceTemplateId(testId, skip, take)).ReturnsAsync((PagedResult<ChecklistQuestion>)null);

            // Act
            var result = await _controller.GetChecklistQuestionByComplianceTemplateId(testId, skip, take);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ChecklistQuestion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChecklistQuestion = new ChecklistQuestion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Success" };
            _mockRepo.Setup(repo => repo.CreateChecklistQuestion(It.IsAny<ChecklistQuestion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(testChecklistQuestion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task Create_ChecklistQuestion_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateChecklistQuestion_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var testChecklistQuestion = new ChecklistQuestion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Updated successfully" };
            _mockRepo.Setup(repo => repo.UpdateChecklistQuestion(It.IsAny<ChecklistQuestion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.UpdateChecklistQuestion(testChecklistQuestion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CreationResponse>(okResult.Value);
            Assert.True(returnValue.Id > 0);
        }

        [Fact]
        public async Task UpdateChecklistQuestion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var testChecklistQuestion = new ChecklistQuestion();
            _mockRepo.Setup(repo => repo.UpdateChecklistQuestion(It.IsAny<ChecklistQuestion>())).ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await _controller.UpdateChecklistQuestion(testChecklistQuestion);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        #endregion

        #region Form-Wise Save Tests

        [Fact]
        public async Task SaveChecklistQuestionForm_WithValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var testChecklistQuestion = new ChecklistQuestion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChecklistQuestionForm(It.IsAny<ChecklistQuestion>())).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChecklistQuestionForm(testChecklistQuestion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChecklistQuestionForm_WithNullData_ReturnsErrorResponse()
        {
            // Act
            var result = await _controller.SaveChecklistQuestionForm(null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("null", result.Message);
        }

        [Fact]
        public async Task SaveChecklistQuestionForm_WithFailedSave_ReturnsErrorResponse()
        {
            // Arrange
            var testChecklistQuestion = new ChecklistQuestion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Failed" };
            _mockRepo.Setup(repo => repo.SaveChecklistQuestionForm(It.IsAny<ChecklistQuestion>())).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChecklistQuestionForm(testChecklistQuestion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Contains("Failed", result.Message);
        }

        #endregion

    }
}

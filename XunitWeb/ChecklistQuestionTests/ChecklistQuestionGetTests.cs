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
    public class ChecklistQuestionControllerTests
    {
        private readonly Mock<IChecklistQuestion> _mockRepo;
        private readonly Mock<ChecklistQuestionRule> _mockRule;
        private readonly ChecklistQuestionController _controller;

        public ChecklistQuestionControllerTests()
        {
            _mockRepo = new Mock<IChecklistQuestion>();
            _mockRule = new Mock<ChecklistQuestionRule>();
            _controller = new ChecklistQuestionController(_mockRepo.Object, _mockRule.Object);
        }

        [Fact]
        public async Task GetAll_ChecklistQuestion_ReturnsOkResult()
        {
            // Arrange
            var expectedData = new List<ChecklistQuestion> { new ChecklistQuestion() };
            _mockRepo.Setup(repo => repo.GetAllChecklistQuestion()).ReturnsAsync(expectedData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedData, okResult.Value);
            _mockRepo.Verify(repo => repo.GetAllChecklistQuestion(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ChecklistQuestion_ThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var exceptionMessage = "Database connection failed";
            _mockRepo.Setup(repo => repo.GetAllChecklistQuestion()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal(exceptionMessage, statusResult.Value);
        }

        [Fact]
        public async Task GetChecklistQuestionById_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            var expectedChecklistQuestion = new ChecklistQuestion { ID = testId };
            _mockRepo.Setup(repo => repo.GetChecklistQuestionById(testId)).ReturnsAsync(expectedChecklistQuestion);

            // Act
            var result = await _controller.GetChecklistQuestionById(testId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedChecklistQuestion, okResult.Value);
        }

        [Fact]
        public async Task GetChecklistQuestionById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            int testId = 999;
            _mockRepo.Setup(repo => repo.GetChecklistQuestionById(testId)).ReturnsAsync((ChecklistQuestion)null);

            // Act
            var result = await _controller.GetChecklistQuestionById(testId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetChecklistQuestionByComplianceTemplateId_ValidId_ReturnsOkResult()
        {
            // Arrange
            int testId = 1;
            int skip = 0;
            int take = 10;
            var expectedData = new List<ChecklistQuestion> { new ChecklistQuestion() };
            var pagedResult = new PagedResult<ChecklistQuestion> { Data = expectedData, TotalCount = expectedData.Count };
            _mockRepo.Setup(repo => repo.GetChecklistQuestionByComplianceTemplateId(testId, skip, take)).ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetChecklistQuestionByComplianceTemplateId(testId, skip, take);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<ChecklistQuestion>>(okResult.Value);
            Assert.Equal(expectedData, returnValue.Data);
            Assert.True(returnValue.TotalCount > 0);
        }

        [Fact]
        public async Task GetChecklistQuestionByComplianceTemplateId_InvalidId_ReturnsNotFound()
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

        [Fact]
        public async Task Create_ChecklistQuestion_ValidData_ReturnsOkResult()
        {
            // Arrange
            var newChecklistQuestion = new ChecklistQuestion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "Created successfully" };
            _mockRepo.Setup(repo => repo.CreateChecklistQuestion(newChecklistQuestion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(newChecklistQuestion);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResponse, okResult.Value);
        }

        [Fact]
        public async Task Create_ChecklistQuestion_NullData_ReturnsBadRequest()
        {
            // Arrange
            ChecklistQuestion nullChecklistQuestion = null;

            // Act
            var result = await _controller.Create(nullChecklistQuestion);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("ChecklistQuestion data is null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task SaveChecklistQuestionForm_ValidData_ReturnsSuccessResponse()
        {
            // Arrange
            var checklistquestion = new ChecklistQuestion();
            var expectedResponse = new CreationResponse { Id = 1, Message = "applied successfully" };
            _mockRepo.Setup(repo => repo.SaveChecklistQuestionForm(checklistquestion)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SaveChecklistQuestionForm(checklistquestion);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("applied successfully", result.Message);
        }

        [Fact]
        public async Task SaveChecklistQuestionForm_NullData_ReturnsErrorResponse()
        {
            // Arrange
            ChecklistQuestion nullChecklistQuestion = null;

            // Act
            var result = await _controller.SaveChecklistQuestionForm(nullChecklistQuestion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Assets data is null.", result.Message);
        }

        [Fact]
        public async Task SaveChecklistQuestionForm_SaveFails_ReturnsErrorResponse()
        {
            // Arrange
            var checklistquestion = new ChecklistQuestion();
            var failedResponse = new CreationResponse { Id = 0, Message = "Save failed" };
            _mockRepo.Setup(repo => repo.SaveChecklistQuestionForm(checklistquestion)).ReturnsAsync(failedResponse);

            // Act
            var result = await _controller.SaveChecklistQuestionForm(checklistquestion);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Id);
            Assert.Equal("Failed to create asset.", result.Message);
        }

    }
}

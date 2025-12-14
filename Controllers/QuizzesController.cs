using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearn.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllQuizzes()
        {
            try
            {
                var quizzes = await _quizService.GetQuizzesAsync();
                return Ok(new { success = true, data = quizzes });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetQuizById(Guid id)
        {
            try
            {
                var quiz = await _quizService.GetQuizByIdAsync(id);
                return Ok(new { success = true, data = quiz });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> CreateQuiz([FromBody] CreateQuizRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var quiz = await _quizService.CreateQuizAsync(request, userId);
                return Ok(new { success = true, data = quiz });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> UpdateQuiz(Guid id, [FromBody] UpdateQuizRequest request)
        {
            try
            {
                var quiz = await _quizService.UpdateQuizAsync(id, request);
                return Ok(new { success = true, data = quiz });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> DeleteQuiz(Guid id)
        {
            try
            {
                await _quizService.DeleteQuizAsync(id);
                return Ok(new { success = true, message = "Quiz deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("course/{courseId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetQuizzesByCourse(Guid courseId)
        {
            try
            {
                var quizzes = await _quizService.GetQuizzesByCourseAsync(courseId);
                return Ok(new { success = true, data = quizzes });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("lesson/{lessonId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetQuizzesByLesson(Guid lessonId)
        {
            try
            {
                var quizzes = await _quizService.GetQuizzesByLessonAsync(lessonId);
                return Ok(new { success = true, data = quizzes });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("{quizId}/questions")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> AddQuestionToQuiz(Guid quizId, [FromBody] CreateQuestionRequest request)
        {
            try
            {
                var question = await _quizService.CreateQuestionAsync(request, quizId);
                return Ok(new { success = true, data = question });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("questions/{questionId}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> UpdateQuestion(Guid questionId, [FromBody] UpdateQuestionRequest request)
        {
            try
            {
                var question = await _quizService.UpdateQuestionAsync(questionId, request);
                return Ok(new { success = true, data = question });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("questions/{questionId}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> RemoveQuestionFromQuiz(Guid questionId)
        {
            try
            {
                await _quizService.DeleteQuestionAsync(questionId);
                return Ok(new { success = true, message = "Question removed successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("{quizId}/submit")]
        [Authorize]
        public async Task<IActionResult> SubmitQuiz(Guid quizId, [FromBody] QuizSubmissionRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _quizService.SubmitQuizAsync(request, userId);
                return Ok(new { success = true, data = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{quizId}/results")]
        [Authorize]
        public async Task<IActionResult> GetQuizResults(Guid quizId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var results = await _quizService.GetQuizResultsAsync(quizId);
                return Ok(new { success = true, data = results });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{quizId}/attempts")]
        [Authorize]
        public async Task<IActionResult> GetQuizAttempts(Guid quizId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var attempts = await _quizService.GetUserQuizResultsAsync(userId);
                return Ok(new { success = true, data = attempts });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID");
            }
            return userId;
        }
    }
}
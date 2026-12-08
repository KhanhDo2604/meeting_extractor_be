using MeetingExtractor.Infrastructure.Persistence;
using MeetingExtractor.Application.Meetings;

using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hangfire;
using Path = System.IO.Path;
using MeetingExtractor.Application.DTOs;

namespace MeetingExtractor.Api.Controllers;

// DTO
public class CreateMeetingRequest
{
    [Required]
    [StringLength(MeetingService.TitleMaxLength, MinimumLength = MeetingService.TitleMinLength)]
    public string Title { get; set; } = string.Empty;
}


[ApiController]
[Route("api/[controller]")]
public class MeetingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly IMeetingService _meetingService;

    public MeetingsController(
        ApplicationDbContext context,
        IBackgroundJobClient backgroundJobClient,
        IMeetingService meetingService)
    {
        _meetingService = meetingService;
        _context = context;
        _backgroundJobClient = backgroundJobClient;
    }

    [HttpGet]
    public async Task<ActionResult<List<MeetingSummaryDto>>> GetAll()
    {
        return await _meetingService.GetAllAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MeetingDetailDto>> GetById(Guid id)
    {
        var meeting = await _meetingService.GetByIdAsync(id);
        return meeting is null ? NotFound() : meeting;
    }

    [HttpPost]
    public async Task<ActionResult<MeetingDetailDto>> Create([FromBody] CreateMeetingRequest request)
    {
        var meeting = await _meetingService.CreateAsync(request.Title);
        return CreatedAtAction(nameof(GetById), new { id = meeting.Id }, meeting);
    }

    [HttpPost("{id}/audio")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadAudio(Guid id, IFormFile audioFile)
    {
        var meeting = await _context.Meetings.FindAsync(id);

        if (meeting is null)
        {
            return NotFound();

        }

        if (audioFile.Length == 0)
            return BadRequest("Audio file is empty.");

        var uploadsPath = Path.Combine(
            Directory.GetCurrentDirectory(), "UploadedAudios");

        var fileName = $"{meeting.Id}_{audioFile.FileName}";
        var filePath = Path.Combine(uploadsPath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await audioFile.CopyToAsync(stream);
        }

        meeting.AudioUrl = filePath;
        await _context.SaveChangesAsync();

        _backgroundJobClient.Enqueue<IMeetingProcessingService>(
            service => service.ProcessMeetingAudioAsync(meeting.Id));

        return Accepted(new { meetingId = meeting.Id, status = "Pending" });
    }
}
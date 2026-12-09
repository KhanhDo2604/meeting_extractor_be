using MeetingExtractor.Application.Meetings;

using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hangfire;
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
    private readonly IMeetingService _meetingService;

    public MeetingsController(
        IMeetingService meetingService)
    {
        _meetingService = meetingService;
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

    [HttpPost("{id:guid}/audio")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MeetingService.MaxAudioSizeBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MeetingService.MaxAudioSizeBytes)]
    public async Task<ActionResult<MeetingDetailDto>> UploadAudio(
    Guid id,
    IFormFile audioFile,
    CancellationToken cancellationToken)
    {
        await using var content = audioFile.OpenReadStream();

        var meeting = await _meetingService.AttachAudioAsync(
            id, content, audioFile.FileName, audioFile.Length, cancellationToken);

        return meeting is null
            ? NotFound()
            : AcceptedAtAction(nameof(GetById), new { id }, meeting);
    }
}
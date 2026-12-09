using MeetingExtractor.Domain.Enums;

namespace MeetingExtractor.Application.DTOs;

public record MeetingSummaryDto(
    Guid Id,
    string Title,
    MeetingStatus Status,
    DateTime CreatedAt);

public record MeetingDetailDto(
    Guid Id,
    string Title,
    MeetingStatus Status,
    DateTime CreatedAt,
    bool HasAudio,
    string? Transcript,
    string? Summary,
    IReadOnlyList<ActionItemDto> ActionItems);

public record ActionItemDto(
    Guid Id,
    string Task,
    string? Owner,
    DateTime? Deadline,
    bool IsDone);
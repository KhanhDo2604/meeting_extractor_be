using System;

namespace MeetingExtractor.Application.common;

public class AppValidationException : Exception
{
    public AppValidationException(string? message) : base(message)
    {
    }
}

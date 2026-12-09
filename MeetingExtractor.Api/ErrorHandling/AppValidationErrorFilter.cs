using System;
using HotChocolate.Execution;
using MeetingExtractor.Application.common;

namespace MeetingExtractor.Api.ErrorHandling;

public class AppValidationErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is not AppValidationException exception)
        {
            return error;
        }

        return error.WithMessage(exception.Message).WithCode("VALIDATION_ERROR");
    }
}

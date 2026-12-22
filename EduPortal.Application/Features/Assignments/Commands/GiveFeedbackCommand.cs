using MediatR;

namespace EduPortal.Application.Features.Assignments.Commands;

public record GiveFeedbackCommand(
    int StudentAssignmentId,
    int TeacherId,
    string Feedback
) : IRequest<bool>;
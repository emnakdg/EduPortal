using MediatR;

namespace EduPortal.Application.Features.Assignments.Commands;

public record SubmitAssignmentCommand(
    int StudentAssignmentId,
    int StudentId,
    int CorrectAnswers,
    int WrongAnswers,
    int EmptyAnswers
) : IRequest<bool>;

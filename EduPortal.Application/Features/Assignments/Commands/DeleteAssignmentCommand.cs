using MediatR;

namespace EduPortal.Application.Features.Assignments.Commands;

public record DeleteAssignmentCommand(int Id, int TeacherId) : IRequest<bool>;
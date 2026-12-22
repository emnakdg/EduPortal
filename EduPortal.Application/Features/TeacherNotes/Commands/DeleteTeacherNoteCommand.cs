using MediatR;

namespace EduPortal.Application.Features.TeacherNotes.Commands;

public record DeleteTeacherNoteCommand(int Id, int TeacherId) : IRequest<bool>;

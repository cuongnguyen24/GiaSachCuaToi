using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.DeleteNote;

public sealed record DeleteNoteCommand(Guid UserId, Guid BookId, Guid NoteId) : IRequest<Result>;

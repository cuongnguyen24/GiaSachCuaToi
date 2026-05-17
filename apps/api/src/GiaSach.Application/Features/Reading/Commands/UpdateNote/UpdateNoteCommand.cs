using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.UpdateNote;

public sealed record UpdateNoteCommand(Guid UserId, Guid BookId, Guid NoteId, int? Page, string Content)
    : IRequest<Result<NoteDto>>;

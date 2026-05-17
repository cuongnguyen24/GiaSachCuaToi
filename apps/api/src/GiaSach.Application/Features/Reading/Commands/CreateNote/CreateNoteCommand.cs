using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.CreateNote;

public sealed record CreateNoteCommand(Guid UserId, Guid BookId, int? Page, string Content)
    : IRequest<Result<NoteDto>>;

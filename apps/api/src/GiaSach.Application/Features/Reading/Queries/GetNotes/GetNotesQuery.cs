using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Reading.Dtos;
using MediatR;

namespace GiaSach.Application.Features.Reading.Queries.GetNotes;

public sealed record GetNotesQuery(Guid UserId, Guid BookId, string? Search, int Page, int PageSize)
    : IRequest<PagedResponse<NoteDto>>;

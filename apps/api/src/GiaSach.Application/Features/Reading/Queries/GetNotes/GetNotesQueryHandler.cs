using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Reading.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Application.Features.Reading.Queries.GetNotes;

public sealed class GetNotesQueryHandler(
    IBookRepository bookRepository,
    IApplicationDbContext dbContext) : IRequestHandler<GetNotesQuery, PagedResponse<NoteDto>>
{
    public async Task<PagedResponse<NoteDto>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return new PagedResponse<NoteDto>(Array.Empty<NoteDto>(), request.Page, request.PageSize, 0);
        }

        var query = dbContext.Notes.Where(x => x.BookId == request.BookId);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(x => x.Content.ToLower().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var skip = (Math.Max(1, request.Page) - 1) * Math.Max(1, request.PageSize);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(x => new NoteDto(x.Id, x.BookId, x.Page, x.Content, x.CreatedAt, x.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResponse<NoteDto>(items, request.Page, request.PageSize, total);
    }
}

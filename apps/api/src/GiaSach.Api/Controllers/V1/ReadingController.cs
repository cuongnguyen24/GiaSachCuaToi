using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Reading.Commands.CreateNote;
using GiaSach.Application.Features.Reading.Commands.CreateQuote;
using GiaSach.Application.Features.Reading.Commands.DeleteNote;
using GiaSach.Application.Features.Reading.Commands.DeleteQuote;
using GiaSach.Application.Features.Reading.Commands.UpdateNote;
using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Application.Features.Reading.Queries.GetNotes;
using GiaSach.Application.Features.Reading.Queries.GetQuotes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiaSach.Api.Controllers.V1;

[Authorize]
public sealed class ReadingController(ISender sender, ICurrentUser currentUser) : BaseApiController
{
    [HttpGet("/api/v{version:apiVersion}/books/{bookId:guid}/notes")]
    public async Task<IActionResult> GetNotes(
        [FromRoute] Guid bookId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var data = await sender.Send(
            new GetNotesQuery(currentUser.UserId.Value, bookId, search, page, pageSize),
            cancellationToken);

        return Ok(ApiResponse<PagedResponse<NoteDto>>.Ok(data, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("/api/v{version:apiVersion}/books/{bookId:guid}/notes")]
    public async Task<IActionResult> CreateNote(
        [FromRoute] Guid bookId,
        [FromBody] NoteRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(
            new CreateNoteCommand(currentUser.UserId.Value, bookId, request.Page, request.Content),
            cancellationToken);

        return result.IsFailure
            ? BadRequest(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<NoteDto>.Ok(result.Value, "Note created successfully.", HttpContext.TraceIdentifier));
    }

    [HttpPut("/api/v{version:apiVersion}/books/{bookId:guid}/notes/{noteId:guid}")]
    public async Task<IActionResult> UpdateNote(
        [FromRoute] Guid bookId,
        [FromRoute] Guid noteId,
        [FromBody] NoteRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(
            new UpdateNoteCommand(currentUser.UserId.Value, bookId, noteId, request.Page, request.Content),
            cancellationToken);

        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<NoteDto>.Ok(result.Value, "Note updated successfully.", HttpContext.TraceIdentifier));
    }

    [HttpDelete("/api/v{version:apiVersion}/books/{bookId:guid}/notes/{noteId:guid}")]
    public async Task<IActionResult> DeleteNote(
        [FromRoute] Guid bookId,
        [FromRoute] Guid noteId,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new DeleteNoteCommand(currentUser.UserId.Value, bookId, noteId), cancellationToken);
        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse.Ok("Note deleted successfully.", HttpContext.TraceIdentifier));
    }

    [HttpGet("/api/v{version:apiVersion}/books/{bookId:guid}/quotes")]
    public async Task<IActionResult> GetQuotes([FromRoute] Guid bookId, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var data = await sender.Send(new GetQuotesQuery(currentUser.UserId.Value, bookId), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<QuoteDto>>.Ok(data, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("/api/v{version:apiVersion}/books/{bookId:guid}/quotes")]
    public async Task<IActionResult> CreateQuote(
        [FromRoute] Guid bookId,
        [FromBody] QuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(
            new CreateQuoteCommand(currentUser.UserId.Value, bookId, request.Page, request.Content),
            cancellationToken);

        return result.IsFailure
            ? BadRequest(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<QuoteDto>.Ok(result.Value, "Quote created successfully.", HttpContext.TraceIdentifier));
    }

    [HttpDelete("/api/v{version:apiVersion}/books/{bookId:guid}/quotes/{quoteId:guid}")]
    public async Task<IActionResult> DeleteQuote(
        [FromRoute] Guid bookId,
        [FromRoute] Guid quoteId,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new DeleteQuoteCommand(currentUser.UserId.Value, bookId, quoteId), cancellationToken);
        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse.Ok("Quote deleted successfully.", HttpContext.TraceIdentifier));
    }
}

public sealed record NoteRequest(int? Page, string Content);
public sealed record QuoteRequest(int? Page, string Content);

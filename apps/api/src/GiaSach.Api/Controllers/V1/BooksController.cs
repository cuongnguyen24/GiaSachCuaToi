using GiaSach.Application.Features.Books.Commands.CreateBook;
using GiaSach.Application.Features.Books.Commands.DeleteBook;
using GiaSach.Application.Features.Books.Commands.UpdateBook;
using GiaSach.Application.Features.Books.Commands.UploadCover;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Books.Queries.GetBookById;
using GiaSach.Application.Features.Books.Queries.GetBooks;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Domain.Books;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiaSach.Api.Controllers.V1;

[Authorize]
public sealed class BooksController(ISender sender, ICurrentUser currentUser) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<BookDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBooks(
        [FromQuery] string? search,
        [FromQuery] BookStatus? status,
        [FromQuery] string? category,
        [FromQuery] string? sortBy,
        [FromQuery] bool descending = true,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var response = await sender.Send(new GetBooksQuery(
            currentUser.UserId.Value,
            search,
            status,
            category,
            sortBy,
            descending,
            page,
            pageSize), cancellationToken);

        return Ok(ApiResponse<PagedResponse<BookDto>>.Ok(response, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("{bookId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BookDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid bookId, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new GetBookByIdQuery(currentUser.UserId.Value, bookId), cancellationToken);
        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<BookDetailDto>.Ok(result.Value, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new CreateBookCommand(
            currentUser.UserId.Value,
            request.Title,
            request.Author,
            request.Description,
            request.Category,
            request.TotalPages,
            request.CurrentPage,
            request.Status,
            request.StartedAt,
            request.FinishedAt,
            request.Rating,
            request.Thoughts), cancellationToken);

        return result.IsFailure
            ? BadRequest(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<BookDetailDto>.Ok(result.Value, "Book created successfully.", HttpContext.TraceIdentifier));
    }

    [HttpPut("{bookId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BookDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromRoute] Guid bookId, [FromBody] UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new UpdateBookCommand(
            currentUser.UserId.Value,
            bookId,
            request.Title,
            request.Author,
            request.Description,
            request.Category,
            request.TotalPages,
            request.CurrentPage,
            request.Status,
            request.StartedAt,
            request.FinishedAt,
            request.Rating,
            request.Thoughts), cancellationToken);

        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<BookDetailDto>.Ok(result.Value, "Book updated successfully.", HttpContext.TraceIdentifier));
    }

    [HttpDelete("{bookId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] Guid bookId, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new DeleteBookCommand(currentUser.UserId.Value, bookId), cancellationToken);
        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse.Ok("Book deleted successfully.", HttpContext.TraceIdentifier));
    }

    [HttpPost("{bookId:guid}/cover")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<BookCoverUploadResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadCover([FromRoute] Guid bookId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        if (file is null || file.Length == 0)
        {
            return BadRequest(ApiResponse.Fail(["Image file is required."], traceId: HttpContext.TraceIdentifier));
        }

        await using var stream = file.OpenReadStream();
        var result = await sender.Send(new UploadBookCoverCommand(
            currentUser.UserId.Value,
            bookId,
            stream,
            file.FileName,
            file.ContentType), cancellationToken);

        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<BookCoverUploadResultDto>.Ok(result.Value, "Cover uploaded successfully.", HttpContext.TraceIdentifier));
    }
}

public sealed record CreateBookRequest(
    string Title,
    string Author,
    string? Description,
    string? Category,
    int TotalPages,
    int CurrentPage,
    BookStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    int? Rating,
    string? Thoughts);

public sealed record UpdateBookRequest(
    string Title,
    string Author,
    string? Description,
    string? Category,
    int TotalPages,
    int CurrentPage,
    BookStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    int? Rating,
    string? Thoughts);

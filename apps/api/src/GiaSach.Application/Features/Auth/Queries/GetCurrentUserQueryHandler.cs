using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Auth.Queries;

public sealed class GetCurrentUserQueryHandler(IUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<UserDto>(new Error("Auth.UserNotFound", "User not found."));
        }

        return Result.Success(new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.AvatarUrl));
    }
}

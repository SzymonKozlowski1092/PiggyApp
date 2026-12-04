using MediatR;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Commands.ChangeUsername;

public sealed record ChangeUsernameCommand(string Username) : IRequest<Result<ProfileResponseDto>>;

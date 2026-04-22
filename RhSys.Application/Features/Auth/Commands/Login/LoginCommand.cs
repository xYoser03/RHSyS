using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Auth.Commands.Login;

public record LoginCommand(LoginDto Dto) : IRequest<TokenResponseDto>;

using MediatR;

namespace BarberApp.Application.Users.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<string>;

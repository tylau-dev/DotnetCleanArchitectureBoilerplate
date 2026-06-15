using MediatR;

namespace Service.Application.Common.Messaging;

/// <summary>
/// Marker interface for commands that do not return a value.
/// </summary>
public interface ICommand : IRequest
{
}

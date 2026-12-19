namespace CompanyManagement.Common.Messaging;

public interface ISender
{
    Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken);

    Task SendAsync(ICommand command, CancellationToken cancellationToken);

    Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken);
}

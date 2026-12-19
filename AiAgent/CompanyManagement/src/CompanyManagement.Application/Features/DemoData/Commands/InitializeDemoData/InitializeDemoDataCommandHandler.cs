using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Application.Features.DemoData.Commands.InitializeDemoData;

internal sealed class InitializeDemoDataCommandHandler(IDatabaseSeeder seeder) : ICommandHandler<InitializeDemoDataCommand>
{
    public async Task HandleAsync(InitializeDemoDataCommand command, CancellationToken cancellationToken)
    {
        await seeder.InitializeAsync(cancellationToken);
    }
}

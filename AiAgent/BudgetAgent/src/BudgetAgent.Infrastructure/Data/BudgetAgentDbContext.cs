using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BudgetAgent.Infrastructure.Data;

public class BudgetAgentDbContext : DbContext
{
    public BudgetAgentDbContext()
    {
    }

    public BudgetAgentDbContext(DbContextOptions<BudgetAgentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Proposal> Proposals { get; set; }

    public DbSet<ProposalTransitionHistory> ProposalTransitionHistories { get; set; }

    public DbSet<ProposalConfidence> ProposalConfidences { get; set; }

    public DbSet<ProposalEvaluation> ProposalEvaluations { get; set; }

    public DbSet<ProposalSnapshot> ProposalSnapshots { get; set; }

    public DbSet<ProposalSnapshotSupplier> ProposalSnapshotSuppliers { get; set; }

    public DbSet<ProposalSnapshotCampaign> ProposalSnapshotCampaigns { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<ActionType>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<ProposalStatus>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<RunTrigger>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<NotificationSeverity>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<PolicyDecision>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<DataQualityFlag>().HaveConversion<string>().HaveMaxLength(30);
        configurationBuilder.Properties<decimal>().HavePrecision(18, 4);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BudgetAgentDbContext).Assembly);
    }
}

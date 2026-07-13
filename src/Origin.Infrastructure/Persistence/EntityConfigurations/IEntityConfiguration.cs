using Microsoft.EntityFrameworkCore;

namespace Origin.Infrastructure.Persistence.EntityConfigurations;

/// <summary>
/// Marker specialization of <see cref="IEntityTypeConfiguration{TEntity}"/> used to identify
/// Origin's own EF Core configurations. Picked up the same way by
/// <c>ModelBuilder.ApplyConfigurationsFromAssembly</c> since it still satisfies the base
/// interface - this exists purely so every configuration in this project has a single,
/// consistent contract to implement.
/// </summary>
public interface IEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : class;

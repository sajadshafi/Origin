using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Origin.Domain.Todos;

namespace Origin.Infrastructure.Persistence.EntityConfigurations.Todos;

public class TodoConfiguration : IEntityConfiguration<Todo>
{
    public void Configure(EntityTypeBuilder<Todo> builder)
    {
        builder.ToTable("todos");

        builder.Property(t => t.Title)
            .HasMaxLength(TodoConstants.MaxTitleLength)
            .IsRequired();
    }
}

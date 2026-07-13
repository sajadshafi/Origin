namespace Origin.SharedKernel.Entities;

public interface ISoftDelete
{
    bool IsDeleted { get; }
    DateTime? DeletedOn { get; }
}

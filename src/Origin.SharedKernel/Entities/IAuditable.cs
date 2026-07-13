namespace Origin.SharedKernel.Entities;

public interface IAuditable
{
    DateTime CreatedOn { get; }
    DateTime? ModifiedOn { get; }
}

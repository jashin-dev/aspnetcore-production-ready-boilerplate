namespace Core.Domain;

public interface IHasTenant
{
    string TenantId { get; }
}

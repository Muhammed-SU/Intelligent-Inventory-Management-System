using AkilliStok.Domain.Common;

namespace AkilliStok.Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? TaxNumber { get; private set; }
    public string? ContactName { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public bool IsActive { get; private set; }

    private Supplier() { }

    public Supplier(string name, string? taxNumber, string? contactName, string? email, string? phone, string? address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        TaxNumber = CleanOptional(taxNumber);
        ContactName = CleanOptional(contactName);
        Email = CleanOptional(email)?.ToLowerInvariant();
        Phone = CleanOptional(phone);
        Address = CleanOptional(address);
        IsActive = true;
    }

    private static string? CleanOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
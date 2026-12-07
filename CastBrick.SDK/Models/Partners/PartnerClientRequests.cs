namespace CastBrick.SDK.Models.Partners;

/// <summary>Request to create a partner client.</summary>
public sealed class CreatePartnerClientRequest
{
    /// <summary>Client name (required).</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Contact person.</summary>
    public string? ContactName { get; set; }
    /// <summary>Contact e-mail.</summary>
    public string? ContactEmail { get; set; }
    /// <summary>Contact phone.</summary>
    public string? ContactPhone { get; set; }
    /// <summary>Internal notes.</summary>
    public string? Notes { get; set; }
    /// <summary>Monthly SMS limit (null = unlimited).</summary>
    public int? MonthlySmsLimit { get; set; }
    /// <summary>Resale price per SMS (Kz).</summary>
    public decimal? ResalePricePerSms { get; set; }
    /// <summary>Draw from an allocated SMS balance.</summary>
    public bool? UsesAllocation { get; set; }
    /// <summary>E-mail the contact when limits are reached.</summary>
    public bool? NotifyContact { get; set; }
}

/// <summary>Request to update a partner client. Optional fields left null keep their current value.</summary>
public sealed class UpdatePartnerClientRequest
{
    /// <summary>Client name (required).</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Contact person.</summary>
    public string? ContactName { get; set; }
    /// <summary>Contact e-mail.</summary>
    public string? ContactEmail { get; set; }
    /// <summary>Contact phone.</summary>
    public string? ContactPhone { get; set; }
    /// <summary>Internal notes.</summary>
    public string? Notes { get; set; }
    /// <summary>Monthly SMS limit (null = unlimited).</summary>
    public int? MonthlySmsLimit { get; set; }
    /// <summary>Resale price per SMS (Kz). Null keeps the current value.</summary>
    public decimal? ResalePricePerSms { get; set; }
    /// <summary>Set to true to remove the resale price.</summary>
    public bool? ClearResalePrice { get; set; }
    /// <summary>Draw from an allocated SMS balance. Null keeps the current value.</summary>
    public bool? UsesAllocation { get; set; }
    /// <summary>E-mail the contact when limits are reached. Null keeps the current value.</summary>
    public bool? NotifyContact { get; set; }
}

/// <summary>A newly created client API key. The full key is only returned once.</summary>
public sealed class CreatedPartnerClientKey
{
    /// <summary>Key ID.</summary>
    public Guid Id { get; set; }
    /// <summary>Key name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Full key (shown only once).</summary>
    public string Key { get; set; } = string.Empty;
}

/// <summary>Result of a CSV import.</summary>
public sealed class PartnerClientImportResult
{
    /// <summary>Clients created.</summary>
    public int Created { get; set; }
    /// <summary>Rows skipped (name already exists).</summary>
    public int Skipped { get; set; }
    /// <summary>Row errors.</summary>
    public List<PartnerClientImportError> Errors { get; set; } = [];
}

/// <summary>A CSV import row error.</summary>
public sealed class PartnerClientImportError
{
    /// <summary>CSV line number.</summary>
    public int Line { get; set; }
    /// <summary>Error message.</summary>
    public string Message { get; set; } = string.Empty;
}

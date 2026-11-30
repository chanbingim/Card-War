using System;
using System.Collections.Generic;

public sealed class RewardCatalogDocument
{
    public int SchemaVersion { get; set; }
    public string CatalogVersion { get; set; } = string.Empty;
    public List<RewardProductData> Products { get; set; } = new();
}

public sealed class RewardProductData
{
    public string catalogId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public int Price { get; set; } = int.MinValue;
    public ECurrency Type { get; set; } = ECurrency.END;
    public List<RewardGrantData> Grants { get; set; } = new();
}

public sealed class RewardGrantData
{
    public string ItemId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public sealed class GrantedReward
{
    public string Type { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public int Amount { get; set; }
}

[Serializable]
public struct BMReward
{
    public string Type;
    public string ItemId;
    public int Amount;
}
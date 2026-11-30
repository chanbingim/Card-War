using System.Text.Json;
using System.Text.Json.Serialization;

namespace IapFulfillment;

/// <summary>Loads the server-owned reward catalog embedded in the Cloud Code module.</summary>
public sealed class CatalogProvider
{
    private const string ResourceName = "IapFulfillment.Data.CurrencyProductGrants.json";

    private readonly Dictionary<string, List<RewardDefinition>>         _rewardsBySku;
    private readonly Dictionary<EProuctsType, List<RewardProductData>>  _productItems = new();

    public CatalogProvider()
    {
        _rewardsBySku = Load();
    }

    public List<GrantedReward> GetRewardsForSku(string sku)
    {
        if (!_rewardsBySku.TryGetValue(sku, out List<RewardDefinition>? rewards))
            throw new InvalidOperationException($"No reward data is configured for SKU: {sku}");

        return rewards.Select(reward => new GrantedReward
        {
            Type = reward.Type.ToString(),
            ItemId = reward.ItemId,
            Amount = reward.Quantity
        }).ToList();
    }

    public List<RewardProductData> GetProductsForType(EProuctsType type)
    {
        if (!_productItems.TryGetValue(type, out List<RewardProductData>? products))
            return null;

        return products.ToList();
    }

    /// <summary>Returns product records and their SKU values for one product type.</summary>
    public ProductSkuListResult GetProductsAndSkusForType(EProuctsType type)
    {
        return CreateProductSkuList(GetProductsForType(type));
    }

    /// <summary>Returns every product record and its SKU values.</summary>
    public ProductSkuListResult GetAllProductsAndSkus()
    {
        List<RewardProductData> products = _productItems.Values
            .SelectMany(items => items)
            .GroupBy(product => product.ProductId, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();

        return CreateProductSkuList(products);
    }

    private static ProductSkuListResult CreateProductSkuList(List<RewardProductData> products)
    {
        return new ProductSkuListResult
        {
            Products = products,
            SkuList = products.Select(product => product.ProductId).ToList()
        };
    }

    private Dictionary<string, List<RewardDefinition>> Load()
    {
        using Stream stream = typeof(CatalogProvider).Assembly
            .GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded reward catalog not found: {ResourceName}");

        RewardCatalogDocument catalog = JsonSerializer.Deserialize<RewardCatalogDocument>(
            stream,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            })
            ?? throw new InvalidOperationException("Reward catalog JSON is empty or invalid.");

        var result = new Dictionary<string, List<RewardDefinition>>(StringComparer.Ordinal);

        foreach (RewardProductData product in catalog.Products)
        {
            string sku = product.ProductId.Trim();
            if (string.IsNullOrWhiteSpace(sku))
                throw new InvalidOperationException("Reward catalog contains an empty productId.");

            var rewards = new List<RewardDefinition>();
            foreach (RewardGrantData grant in product.Grants)
            {
                string itemId = grant.ItemId.Trim();
                if (string.IsNullOrWhiteSpace(itemId) || grant.Quantity <= 0)
                    throw new InvalidOperationException($"Invalid reward entry for SKU {sku}.");

                RewardType type = itemId.ToLowerInvariant() switch
                {
                    "gold" => RewardType.Gold,
                    "gem" => RewardType.Gem,
                    _ => RewardType.Item
                };

                rewards.Add(new RewardDefinition(
                    type,
                    type == RewardType.Item ? itemId : string.Empty,
                    grant.Quantity));
            }

            if (rewards.Count == 0)
                throw new InvalidOperationException($"Reward catalog has no grants for SKU {sku}.");

            if (!_productItems.TryGetValue(product.Type, out List<RewardProductData>? products))
            {
                products = new List<RewardProductData>();
                _productItems.Add(product.Type, products);
            }
            products.Add(product);

            if (!result.TryAdd(sku, rewards))
                throw new InvalidOperationException($"Duplicate SKU in reward catalog: {sku}");
        }

        return result;
    }
}

public sealed class ProductSkuListResult
{
    public List<RewardProductData> Products { get; set; } = new();
    public List<string> SkuList { get; set; } = new();
}

public sealed class RewardCatalogDocument
{
    public int SchemaVersion { get; set; }
    public string CatalogVersion { get; set; } = string.Empty;
    public List<RewardProductData> Products { get; set; } = new();
}

public enum EProuctsType
{
    Gold,
    Cash,
    Energy,
    Ticket,
    Key,
    Package,
    Token,
    Gem,
    END,
}

public sealed class RewardProductData
{
    public string catalogId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public int Price { get; set; } = int.MinValue;
    public EProuctsType Type { get; set; } = EProuctsType.END;
    public List<RewardGrantData> Grants { get; set; } = new();
}

public sealed class RewardGrantData
{
    public string ItemId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public enum RewardType
{
    Gold,
    Gem,
    Item
}

public sealed record RewardDefinition(RewardType Type, string ItemId, int Quantity);

public sealed class GrantedReward
{
    public string Type { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public int Amount { get; set; }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CosmosTriggerDemo;

public class Order
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("customerId")]
    public string CustomerId { get; set; } = string.Empty;

    [JsonPropertyName("product")]
    public string Product { get; set;  } = string.Empty;

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }


    [JsonPropertyName("createdAt")]
    public DateTime? CreatedAt {  get; set; }
}

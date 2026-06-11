using System.Text.Json.Serialization;

namespace BreweryApi;

public class Brewery
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("address_1")]
    public string Address { get; set; } = string.Empty;

    [JsonPropertyName("brewery_type")]
    public string BreweryType { get; set; } = string.Empty;

    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("state_province")]
    public string StateProvince { get; set; } = string.Empty;

    [JsonPropertyName("postal_code")]
    public string PostalCode { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("website_url")]
    public string WebsiteUrl { get; set; } = string.Empty;
}
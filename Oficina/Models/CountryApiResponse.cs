using System.Text.Json.Serialization;


namespace MyCoreApp.Models;


public class CountryApiResponse

{

    [JsonPropertyName("data")]

    public CountryData? Data { get; set; }

}


public class CountryData

{

    [JsonPropertyName("objects")]

    public List<CountryObject> Objects { get; set; } = new();

}


public class CountryObject

{

    [JsonPropertyName("names")]

    public CountryNames? Names { get; set; }


    [JsonPropertyName("codes")]

    public CountryCodes? Codes { get; set; }


    [JsonPropertyName("flag")]

    public CountryFlag? Flag { get; set; }

}


public class CountryNames

{

    [JsonPropertyName("common")]

    public string? Common { get; set; }


    [JsonPropertyName("official")]

    public string? Official { get; set; }

}


public class CountryCodes

{

    [JsonPropertyName("alpha_2")]

    public string? Alpha2 { get; set; }

}

public class CountryFlag

{

    [JsonPropertyName("emoji")]

    public string? Emoji { get; set; }

}



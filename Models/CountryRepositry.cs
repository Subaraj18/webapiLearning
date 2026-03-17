namespace WebApplication1.Models
{
    public static class CountryRepositry
    {
        public static List<Country> GetCountries { get; set; }  = new List<Country>
        {
           new Country { Id = 1, Name = "USA", Continent = "North America", CountryCode = "US", Currency = "USD" },
            new Country { Id = 2, Name = "UK", Continent = "Europe", CountryCode = "GB", Currency = "GBP" },
            new Country { Id = 3, Name = "India", Continent = "Asia", CountryCode = "IN", Currency = "INR" },
            new Country { Id = 4, Name = "Canada", Continent = "North America", CountryCode = "CA", Currency = "CAD" },
            new Country { Id = 5, Name = "Mexico", Continent = "North America", CountryCode = "MX", Currency = "MXN" },
            new Country { Id = 6, Name = "Brazil", Continent = "South America", CountryCode = "BR", Currency = "BRL" },
            new Country { Id = 7, Name = "Germany", Continent = "Europe", CountryCode = "DE", Currency = "EUR" },
            new Country { Id = 8, Name = "France", Continent = "Europe", CountryCode = "FR", Currency = "EUR" },
            new Country { Id = 9, Name = "Japan", Continent = "Asia", CountryCode = "JP", Currency = "JPY" },
            new Country { Id = 10, Name = "Australia", Continent = "Oceania", CountryCode = "AU", Currency = "AUD" },
            new Country { Id = 11, Name = "China", Continent = "Asia", CountryCode = "CN", Currency = "CNY" },
            new Country { Id = 12, Name = "South Africa", Continent = "Africa", CountryCode = "ZA", Currency = "ZAR" },
            new Country { Id = 13, Name = "Spain", Continent = "Europe", CountryCode = "ES", Currency = "EUR" }
        };
    }
}

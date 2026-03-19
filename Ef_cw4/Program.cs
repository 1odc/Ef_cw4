// See https://aka.ms/new-console-template for more information
using System.Diagnostics.Metrics;
using System.Text;
using Ef_cw4.Data;
using Ef_cw4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = Encoding.UTF8;
GamesContextFactory contextFactory = new GamesContextFactory();
using GamesContext context = contextFactory.CreateDbContext(args);
//var cities = await context.Cities
//    .Include(t => t.Country).ToListAsync();
//cities = cities.Where(t => t.CountryId == 1).ToList();
//foreach (var city in cities)
//   Console.WriteLine($"{city.Name}, {city.Country.Name}");
Console.WriteLine(" ----- Приклад неявного (implicit) завантаження- ");
//// 2
var cities = context.Cities
.Include(t => t. Country). Where(t=>t. CountryId == 1);
foreach (var city in cities)
    Console.WriteLine($"{city.Name}, {city.Country.Name}");

Console.WriteLine(" ----- Приклад явного (explicit) завантаження ------ ");
City kyivCity = await context.Cities.FirstAsync(t => t.Name == "Kyiv");
//await context. Entry(kyivCity) .Reference(t => t. Country) . LoadAsync();
Console.WriteLine($"{kyivCity.Name} {kyivCity.Country.Name}");




async Task SeedCountries()
{
    if (!context.Countries.Any())
    {
        Country country1 = new Country { Name = "Ukraine" };
        Country country2 = new Country { Name = "Sweden" };
        Country country3 = new Country { Name = "GreatBritain" };
        await context.Countries.AddRangeAsync(country1, country2, country3);
        context.SaveChangesAsync();
        Console.WriteLine("Added");
    }
}

async Task SeedData()
{
    try
    {
        Country country1 = await context.Countries.FirstAsync(t => t.Name == "Ukraine");
        Country country2 = await context.Countries.FirstAsync(t => t.Name == "Sweden");
        Country country3 = await context.Countries.FirstAsync(t => t.Name == "GreatBritain");
        City city1 = new City { Name = "Kyiv", Country = country1 };
        City city8 = new City { Name = "Lviv", Country = country1 };
        City city2 = new City { Name = "Kryvyi Rig", Country = country1 };
        City city3 = new City { Name = "Stockholm", Country = country2 };
        City city9 = new City { Name = "Upsala", Country = country2 };
        City city4 = new City { Name = "London", Country = country3 };
        City city5 = new City { Name = "High Uikom", Country = country3 };
        City city6 = new City { Name = "Manchester", Country = country3 };
        City city7 = new City { Name = "Liverpool", Country = country3 };
        await context.AddRangeAsync(city1, city2, city3, city4, city5, city6, city7, city8, city9);
        await context.SaveChangesAsync();
        Studio studio1 = new Studio { Name = "4A Games" };
        Studio studio6 = new Studio { Name = "Playrix" };
        Studio studio2 = new Studio { Name = "Tencent" };
        Studio studio3 = new Studio { Name = "Nintendo" };
        Studio studio4 = new Studio { Name = "Take-Two Interactive" };
        Studio studio5 = new Studio { Name = "Room 8 Group" };
        studio1.Cities.Add(city1);
        studio1.Cities.Add(city8);
        studio2.Cities.Add(city2);
        studio2.Cities.Add(city8);
        studio3.Cities.Add(city4);
        studio3.Cities.Add(city6);
        studio3.Cities.Add(city9);
        studio4.Cities.Add(city5);
        studio5.Cities.Add(city4);
        studio5.Cities.Add(city6);
        studio5.Cities.Add(city1);
        studio5.Cities.Add(city2);
        studio5.Cities.Add(city8);
        await context.Studios.AddRangeAsync(studio1, studio2, studio3, studio4, studio5, studio6);
        await context.SaveChangesAsync();
        Game game1 = new Game { Title = "GTA 6", Studio = studio2, GameStyle = GameStyle.SinglePerson };
        Game game2 = new Game { Title = "STALKER", Studio = studio1, GameStyle = GameStyle.MultiPerson };
        Game game3 = new Game { Title = "Crimson Desert", Studio = studio3, GameStyle = GameStyle.SinglePerson };
        Game game4 = new Game { Title = "Little Nightmares 3", Studio = studio4, GameStyle = GameStyle.MultiPerson };
        Game game5 = new Game { Title = "Fable ", Studio = studio5, GameStyle = GameStyle.MultiPerson };
        Game game6 = new Game { Title = "Forza Horizon 6", Studio = studio6, GameStyle = GameStyle.SinglePerson };
        Game game7 = new Game { Title = "Death Stranding 2", Studio = studio2, GameStyle = GameStyle.SinglePerson };
        Game game8 = new Game { Title = "Resident Evil: Requiem", Studio = studio4, GameStyle = GameStyle.MultiPerson };
        await context.Games.AddRangeAsync(game1, game2, game3, game4, game5, game6,
            game7, game8);
        await context.SaveChangesAsync();
        Console.WriteLine("Дані збережені успішно!");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}
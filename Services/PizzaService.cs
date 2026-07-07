using WebApplication1.Models;
using WebApplication1.DTOs;

namespace WebApplication1.Services;

public  class PizzaService
{
    static List<Pizza> Pizzas {get;}
    static int nextId = 5;
    static PizzaService()
    {
        Pizzas = new List<Pizza>
        {
            new Pizza {Id = 1, Name = "Classic Italian", IsGlutenFree = false, Price = 38},
            new Pizza {Id  = 2, Name = " Veggie", IsGlutenFree = true, Price = 40 },
            new Pizza {Id = 3, Name = "Peperoni", IsGlutenFree = false, Price = 35},
            new Pizza {Id = 4, Name = "Four-Cheese", IsGlutenFree = false, Price = 30}


        };
    }
    public static List<Pizza> GetAll() => Pizzas;
    public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id ==id);
    public static void Add(Pizza pizza)
    {
        pizza.Id = nextId++;
        Pizzas.Add(pizza);
    }
    public static void Delete(int id)
    {
        var pizza = Get(id);
        if (pizza is null)
        return;
        Pizzas.Remove(pizza);
    }
    public static void Update(Pizza pizza)
    {
        var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
        if (index == -1)
            return ;
        Pizzas[index] = pizza;
    }
    public static PizzaPromocaoDto? GetPromocao(int id)
    {
        var pizza = Get(id);
        if (pizza is null)
            return null;
        
        return new PizzaPromocaoDto
        {
            Id = pizza.Id,
            Name = pizza.Name,
            PrecoOriginal = pizza.Price,
            PrecoComDesconto = pizza.Price * 0.9m
        };
    }
}   

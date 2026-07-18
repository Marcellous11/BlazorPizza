namespace BlazingPizza.Data;

public class PizzaService
{
    public Task<Pizza[]> GetPizzasAsync()
    {
    // Call your data access technology here
    return Task.FromResult(new Data.Pizza[]{
        new Data.Pizza{PizzaId = 1, Name = "Da Best Ever",Description = "Seriously, its the best ever", Price= 10000 ,Vegetarian =false,Vegan = false}
    });
    }
}
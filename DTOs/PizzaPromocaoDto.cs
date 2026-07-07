namespace WebApplication1.DTOs;

public class PizzaPromocaoDto
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal PrecoOriginal { get; set; }

    public decimal PrecoComDesconto { get; set; }
}


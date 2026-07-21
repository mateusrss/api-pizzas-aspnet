using WebApplication1.Models;

using Microsoft.AspNetCore.Authorization;
using WebApplication1.Services;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    public PizzaController()
    {
    }
    [AllowAnonymous]
    [HttpGet]

    public ActionResult<List<Pizza>> GetAll() =>
        PizzaService.GetAll();

    [HttpGet("{id}")]
    public ActionResult<Pizza> Get(int id)
    {
        var pizza = PizzaService.Get(id);
        if (pizza == null)
            return NotFound();
        return pizza;
    }

    [HttpPost]
    public ActionResult<Pizza> Create(Pizza pizza)
    {
        PizzaService.Add (pizza);
        return CreatedAtAction(nameof(Get), new {id = pizza.Id}, pizza);
    }

    [HttpPut("{id}")]
    public ActionResult<Pizza> Update(int id, Pizza pizza)
    {
        if (id != pizza.Id)
            return BadRequest();
        
        var existingPizza = PizzaService.Get(id);
        if (existingPizza is null)
        return NotFound();

        PizzaService.Update(pizza);
        return NoContent();    
    }

    [HttpDelete("{id}")]
    public ActionResult<Pizza> Delete(int id)
    {
        var pizza = PizzaService.Get(id);

        if (pizza is null)
            return NotFound();
        PizzaService.Delete(id);

        

        PizzaService.Delete(id);
        return NoContent();
    }
    [HttpGet("promocao/{id}")]
    public ActionResult<PizzaPromocaoDto> GetPromocao(int id)
    {
        var promocao = PizzaService.GetPromocao(id);
        if (promocao is null)
            return NotFound();
         return promocao;


    }
}

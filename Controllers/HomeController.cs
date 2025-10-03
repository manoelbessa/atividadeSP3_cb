using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Cliente cliente1 = new Cliente(1,"Manoel","111.111.111.525.12","manoel.bessa@gmail.com","Madruga");
        Cliente cliente2 = new Cliente(2,"jOAO ","111.111.111.525.12","manoel.bessa@gmail.com","Madruga");
        Cliente cliente3 = new Cliente(3,"Manoel","111.111.111.525.12","manoel.bessa@gmail.com","Madruga");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        ViewBag.listaClientes = listaClientes;

        Fornecedor fornecedor1 = new Fornecedor(1, "Senai", "111.111.2222/1222-01" ,"senai@gmail.com");
        Fornecedor fornecedor2 = new Fornecedor(1, "Senai", "111.111.2222/1222-01" ,"senai@gmail.com");
        List<Fornecedor> listaFornecedor = new List<Fornecedor>();
        listaFornecedor.Add(fornecedor1);
        listaFornecedor.Add(fornecedor2);

        ViewBag.listaFornecedor = listaFornecedor;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

using Microsoft.AspNetCore.Mvc;
using products_back.DataSimulation;
using products_back.Models;
using System.Collections.Generic;





namespace products_back.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]

    public class ProductAPIController :ControllerBase
    {


        private readonly ProductDataSimulation _Context;

        public ProductAPIController(ProductDataSimulation Context)
        {
            _Context = Context;
     
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var Products = _Context.Products.ToList();

            return Ok(Products);
        }
    }
} 

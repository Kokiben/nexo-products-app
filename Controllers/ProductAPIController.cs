using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using products_back.DataSimulation;
using products_back.Models;
using System.Collections.Generic;





namespace products_back.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize(Roles = "Admin")] // Only Admin can access
    public class ProductAPIController :ControllerBase
    {


        private readonly ProductDataSimulation _Context;

        public ProductAPIController(ProductDataSimulation Context)
        {
            _Context = Context;
     
        }

        [HttpGet]
       // [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetAllProducts()
        {
            var Products = _Context.Products.ToList();

            return Ok(Products);
        }


        [HttpGet("{id}")]
       // [ProducesResponseType(StatusCodes.Status200OK)]
       // [ProducesResponseType(StatusCodes.Status400BadRequest)]
       // [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult GetProductById(int id)
        {
            var product = _Context.Products.FirstOrDefault(p => p.Id == id);

            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

    }
} 

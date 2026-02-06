using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using products_back.Models;
using products_back.Services;
using System.Collections.Generic;





namespace products_back.Controllers
{
    [ApiController]
    [Route("api/products")]
    //[Authorize(Roles = "Admin")] // Only Admin can access
    public class ProductAPIController :ControllerBase
    {


        private readonly ProductService _productService;

        public ProductAPIController(ProductService productService)
        {
            _productService = productService;
     
        }

        [HttpGet]
       // [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetAllProducts()
        {
           

            return Ok(_productService.GetAll());
        }


        [HttpGet("{id}")]
       // [ProducesResponseType(StatusCodes.Status200OK)]
       // [ProducesResponseType(StatusCodes.Status400BadRequest)]
       // [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult GetProductById(int id)
        {
            var product = _productService.GetProductById(id);

            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddProduct(Product product)
        {
            try
            {
                _productService.AddNew(product);
                return Ok(product);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // [ProducesResponseType(StatusCodes.Status400BadRequest)]
        // [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var product = _productService.Update(id, updatedProduct);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // [ProducesResponseType(StatusCodes.Status400BadRequest)]
        // [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteProduct(int id)
        {
           _productService.Delete(id);

            return NoContent();
        }



    }
} 

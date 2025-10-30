using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace CustomExceptionHandling_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {


        [HttpGet("divide")]
        public IActionResult Divide(int a, int b)
        {
            return Ok(a / b); // System exception if b=0
        }

        [HttpGet("null")]
        public IActionResult NullReference()
        {
            string? text = null;
            return Ok(text!.ToUpper()); // System exception
        }
    }
}
  

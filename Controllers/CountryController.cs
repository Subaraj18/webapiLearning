using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly ILogger<CountryController> _logger;
        public CountryController(ILogger<CountryController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public List<Country> Get()
        {
            return CountryRepositry.GetCountries;

        }
        [HttpGet("{Id}")]
        public Country GetById(int Id)
        {
            return CountryRepositry.GetCountries.Where(n => n.Id == Id).FirstOrDefault();

        }
    }
}

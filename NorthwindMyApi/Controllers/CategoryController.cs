using Microsoft.AspNetCore.Mvc;
using NorthwindMyApi.Application.Data;
using NorthwindMyApi.Application.Services;

namespace NorthwindMyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllCategoriesAsync();
            return Ok(categories);
        }

    }
}

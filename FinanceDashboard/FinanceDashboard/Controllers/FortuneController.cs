using FinanceDashboard.Client.DTO;
using FinanceDashboard.Client.Model;
using FinanceDashboard.Client.Services;
using FinanceDashboard.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinanceDashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FortuneController : ControllerBase
    {

        private readonly IFortuneService _fortuneService;
        private readonly IConfiguration configuration;

        public FortuneController(IFortuneService fortuneService, IConfiguration configuration)
        {
            _fortuneService = fortuneService;
            this.configuration = configuration;
        }

        [HttpPost]
        [ProducesResponseType(typeof(FortuneModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<FortuneModel> Create([FromBody] FortuneDTO request)
        {
            var created = _fortuneService.AddLatestFortune(request);

            //var newEntry = GetFortuneById(created.Guid);

            return CreatedAtAction(nameof(GetFortuneById), new { id = created.Guid }, created);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(FortuneModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFortuneById(Guid id)
        {
            FortuneModel model = _fortuneService.GetFortuneById(id);

            if(model == null)
            {
                return NotFound();
            }
            return Ok(model);
        }

    }
}

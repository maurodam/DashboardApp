using DashboardApp.Data;
using DashboardApp.Models;
using DashboardApp.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DashboardAppAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class DraggableElementController : ControllerBase
    {
        private readonly DashboardAppDbContext _dashboardAppDbContext;
        private readonly ILogger<DraggableElementController> _logger;

        public DraggableElementController(DashboardAppDbContext dashboardAppDbContext, ILogger<DraggableElementController> logger)
        {
            _dashboardAppDbContext = dashboardAppDbContext;
            _logger = logger;
        }

        [HttpGet("GetElements")]
        public async Task<ActionResult<IEnumerable<Elements>>> GetElements()
        {
            var elements = await _dashboardAppDbContext.Elements
                .OrderBy(o => o.Name)
                .ToListAsync();

            return Ok(elements);
        }

        [HttpGet("GetCoordinate")]
        public async Task<ActionResult<ElementCoordinate>> GetCoordinate([FromQuery] int elementId)
        {
            try
            {
                var element = await _dashboardAppDbContext.ElementCoordinate
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.ElementId == elementId);

                if (element == null)
                {
                    return NotFound("Elemento non trovato.");
                }

                return Ok(element);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il recupero delle coordinate per elementId {ElementId}", elementId);
                return Problem("Errore interno del server", statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("SaveCoordinate")]
        public async Task<ActionResult<ElementCoordinate>> SaveCoordinate([FromBody] SaveCoordinateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var existingElement = await _dashboardAppDbContext.ElementCoordinate
                    .FirstOrDefaultAsync(e => e.ElementId == request.ElementId);

                if (existingElement == null)
                {
                    existingElement = new ElementCoordinate
                    {
                        ElementId = request.ElementId,
                        Name = request.Name,
                        X = request.X,
                        Y = request.Y,
                    };

                    _dashboardAppDbContext.ElementCoordinate.Add(existingElement);
                }
                else
                {
                    existingElement.Name = request.Name;
                    existingElement.X = request.X;
                    existingElement.Y = request.Y;
                }

                await _dashboardAppDbContext.SaveChangesAsync();

                return Ok(existingElement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore durante il salvataggio delle coordinate per elementId {ElementId}", request.ElementId);
                return Problem("Errore interno del server", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}

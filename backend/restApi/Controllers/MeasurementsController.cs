using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using restApi.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace restApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeasurementsController : ControllerBase
    {
        private readonly IMeasurementsRepo _measurementService;
        public MeasurementsController(IMeasurementsRepo measurementService)
        {
            _measurementService = measurementService;
        }
        // GET: api/<MeasurementsController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<IEnumerable<Measurement>> Get([FromHeader] int? startTime = null, [FromHeader]int? endTime = null, [FromHeader] string? sortBy = null)
        {
            if (_measurementService.Count == 0)
            {
                return NoContent();
            }
            return Ok(_measurementService.GetAllMeasurements(startTime, endTime, sortBy));
        }

        // GET api/<MeasurementsController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Measurement> Get(int id)
        {
            Measurement? measurement = _measurementService.GetMeasurementById(id);
            if (measurement == null)
            {
                return NotFound();
            }
            return Ok(measurement);
        }
		// GET api/Measurements/statistics
		[HttpGet("statistics")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public ActionResult<MeasurementStatistics> GetStatistics(int startTime, int endTime)
		{
			if (startTime > endTime)
			{
				return BadRequest("Starttidspunktet skal være før sluttidspunktet.");
			}

			MeasurementStatistics? statistics =
				_measurementService.GetStatisticsByPeriod(startTime, endTime);

			if (statistics == null)
			{
				return NoContent();
			}

			return Ok(statistics);
		}

        // POST api/<MeasurementsController>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult Post([FromBody] Measurement value)
        {
            if (value == null)
            {
                return BadRequest();
            }
            Measurement measurement = _measurementService.AddMeasurement(value);
            return CreatedAtAction(nameof(Get), new { id = measurement.Id }, measurement);
        }

        // PUT api/<MeasurementsController>/5
        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult Put(int id, [FromBody] Measurement value)
        {
            if (value == null)
            {
                return BadRequest();
            }
            Measurement? measurement = _measurementService.GetMeasurementById(id);
            if (measurement == null)
            {
                return NotFound();
            }
            return Ok(_measurementService.UpdateMeasurement(id, value));

        }

        // DELETE api/<MeasurementsController>/5
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult Delete(int id)
        {
            Measurement? measurement = _measurementService.GetMeasurementById(id);
            if (measurement == null)
            {
                return NotFound();
            }
            _measurementService.DeleteMeasurement(id);
            return Ok();
        }


    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleSimCardAssignmentDetailsBackend.Data;

namespace VehicleSimCardAssignmentDetailsBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleSimAssignmentsController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;

        public VehicleSimAssignmentsController(VehicleSimCardAssignContext context)
        {
            _context = context;
        }

        [HttpGet("view")]
        public async Task<IActionResult> GetFromView()
        {
            var data = await _context.VwVehicleSimCardAssignments.ToListAsync();
            return Ok(data);
        }
    }
}

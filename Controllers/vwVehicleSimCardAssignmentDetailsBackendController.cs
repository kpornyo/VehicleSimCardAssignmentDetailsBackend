using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleSimCardAssignmentDetailsBackend.Data;
using VehicleSimCardAssignmentDetailsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace VehicleSimCardAssignmentDetailsBackend.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class vwVehicleSimCardAssignmentDetailsBackendController : ControllerBase
    {
        public class VwVehicleSimCardAssignmentsController : ControllerBase
        {
            private readonly VehicleSimCardAssignContext _context;

            public VwVehicleSimCardAssignmentsController(VehicleSimCardAssignContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetAll()
            {
                var result = await _context.VwVehicleSimCardAssignments
                    .AsNoTracking()
                    .OrderByDescending(x => x.VsaStartDate)
                    .ToListAsync();
                return Ok(result);
            }

            [HttpGet("by-vehicle/{vrnName}")]
            public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetByVehicle(string vrnName)
            {
                var result = await _context.VwVehicleSimCardAssignments
                    .AsNoTracking()
                    .Where(x => x.VrnName != null && x.VrnName.Contains(vrnName))
                    .ToListAsync();
                return Ok(result);
            }

            [HttpGet("active")]
            public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetActive()
            {
                var result = await _context.VwVehicleSimCardAssignments
                    .AsNoTracking()
                    .Where(x => x.VsaActive == true)
                    .ToListAsync();
                return Ok(result);
            }

            [HttpGet("vendor/{vendor}")]
            public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetByVendor(string vendor)
            {
                var result = await _context.VwVehicleSimCardAssignments
                    .AsNoTracking()
                    .Where(x => x.TrkVendor != null && x.TrkVendor.Contains(vendor))
                    .ToListAsync();
                return Ok(result);
            }
        }
    }
}

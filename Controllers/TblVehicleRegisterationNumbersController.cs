using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleSimCardAssignmentDetailsBackend.Data;
using VehicleSimCardAssignmentDetailsBackend.Models;

namespace VehicleSimCardAssignmentDetailsBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TblVehicleRegisterationNumbersController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;

        public TblVehicleRegisterationNumbersController(VehicleSimCardAssignContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblVehicleRegisterationNumber>>> GetTblVehicleRegisterationNumbers()
        {
            return await _context.TblVehicleRegisterationNumbers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TblVehicleRegisterationNumber>> GetTblVehicleRegisterationNumber(int id)
        {
            var tblVehicleRegisterationNumber = await _context.TblVehicleRegisterationNumbers.FindAsync(id);

            if (tblVehicleRegisterationNumber == null)
            {
                return NotFound();
            }

            return tblVehicleRegisterationNumber;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblVehicleRegisterationNumber(int id, TblVehicleRegisterationNumber tblVehicleRegisterationNumber)
        {
            if (id != tblVehicleRegisterationNumber.VrnIdpk)
            {
                return BadRequest();
            }

            _context.Entry(tblVehicleRegisterationNumber).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblVehicleRegisterationNumberExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<TblVehicleRegisterationNumber>> PostTblVehicleRegisterationNumber(TblVehicleRegisterationNumber tblVehicleRegisterationNumber)
        {
            _context.TblVehicleRegisterationNumbers.Add(tblVehicleRegisterationNumber);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTblVehicleRegisterationNumber", new { id = tblVehicleRegisterationNumber.VrnIdpk }, tblVehicleRegisterationNumber);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblVehicleRegisterationNumber(int id)
        {
            var tblVehicleRegisterationNumber = await _context.TblVehicleRegisterationNumbers.FindAsync(id);
            if (tblVehicleRegisterationNumber == null)
            {
                return NotFound();
            }

            _context.TblVehicleRegisterationNumbers.Remove(tblVehicleRegisterationNumber);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TblVehicleRegisterationNumberExists(int id)
        {
            return _context.TblVehicleRegisterationNumbers.Any(e => e.VrnIdpk == id);
        }
    }
}

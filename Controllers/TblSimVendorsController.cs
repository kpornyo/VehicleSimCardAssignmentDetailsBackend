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
    public class TblSimVendorsController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;

        public TblSimVendorsController(VehicleSimCardAssignContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblSimVendor>>> GetTblSimVendors()
        {
            return await _context.TblSimVendors.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TblSimVendor>> GetTblSimVendor(int id)
        {
            var tblSimVendor = await _context.TblSimVendors.FindAsync(id);

            if (tblSimVendor == null)
            {
                return NotFound();
            }

            return tblSimVendor;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblSimVendor(int id, TblSimVendor tblSimVendor)
        {
            if (id != tblSimVendor.SvdIdpk)
            {
                return BadRequest();
            }

            _context.Entry(tblSimVendor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblSimVendorExists(id))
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
        public async Task<ActionResult<TblSimVendor>> PostTblSimVendor(TblSimVendor tblSimVendor)
        {
            _context.TblSimVendors.Add(tblSimVendor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTblSimVendor", new { id = tblSimVendor.SvdIdpk }, tblSimVendor);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblSimVendor(int id)
        {
            var tblSimVendor = await _context.TblSimVendors.FindAsync(id);
            if (tblSimVendor == null)
            {
                return NotFound();
            }

            _context.TblSimVendors.Remove(tblSimVendor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TblSimVendorExists(int id)
        {
            return _context.TblSimVendors.Any(e => e.SvdIdpk == id);
        }
    }
}

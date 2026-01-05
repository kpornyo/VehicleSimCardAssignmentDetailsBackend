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
    public class TblTrackersController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;

        public TblTrackersController(VehicleSimCardAssignContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblTracker>>> GetTblTrackers()
        {
            return await _context.TblTrackers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TblTracker>> GetTblTracker(int id)
        {
            var tblTracker = await _context.TblTrackers.FindAsync(id);

            if (tblTracker == null)
            {
                return NotFound();
            }

            return tblTracker;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblTracker(int id, TblTracker tblTracker)
        {
            if (id != tblTracker.TrkIdpk)
            {
                return BadRequest();
            }

            _context.Entry(tblTracker).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblTrackerExists(id))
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
        public async Task<ActionResult<TblTracker>> PostTblTracker(TblTracker tblTracker)
        {
            _context.TblTrackers.Add(tblTracker);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTblTracker", new { id = tblTracker.TrkIdpk }, tblTracker);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblTracker(int id)
        {
            var tblTracker = await _context.TblTrackers.FindAsync(id);
            if (tblTracker == null)
            {
                return NotFound();
            }

            _context.TblTrackers.Remove(tblTracker);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TblTrackerExists(int id)
        {
            return _context.TblTrackers.Any(e => e.TrkIdpk == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleSimCardAssignmentDetailsBackend.Data;
using VehicleSimCardAssignmentDetailsBackend.DTOs;
using VehicleSimCardAssignmentDetailsBackend.Models;

namespace VehicleSimCardAssignmentDetailsBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TblVehicleSimCardAssignmentsController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;

        public TblVehicleSimCardAssignmentsController(VehicleSimCardAssignContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetTblVehicleSimCardAssignments()
        {
            var data = await _context.TblVehicleSimCardAssignments
                .Select(v => new VehicleSimAssignmentDto
                {
                    VsaIdpk = v.VsaIdpk,
                    VsaVehicleRegisterationNumberIdfk = v.VsaVehicleRegisterationNumberIdfk,
                    VsaSimvendorIdfk = v.VsaSimvendorIdfk,
                    VsaMobileNumber = v.VsaMobileNumber,
                    VsaTrackerVendorIdfk = v.VsaTrackerVendorIdfk,
                    VsaTrackerUrlIdfk = v.VsaTrackerUrlIdfk,
                    VsaStartDate = v.VsaStartDate,
                    VsaEndDate = v.VsaEndDate,
                    VsaActive = v.VsaActive,
                    VsaRemarks = v.VsaRemarks
                })
                .ToListAsync();

            return Ok(data);
        }
        //public async Task<ActionResult<IEnumerable<VwVehicleSimCardAssignment>>> GetTblVehicleSimCardAssignments()
        //{
        //    return await _context.VwVehicleSimCardAssignments.ToListAsync();
        //}

        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleSimAssignmentDto>> GetTblVehicleSimCardAssignment(int id)
        {
            var v = await _context.TblVehicleSimCardAssignments.FindAsync(id);

            if (v == null)
                return NotFound();

            return Ok(new VehicleSimAssignmentDto
            {
                VsaIdpk = v.VsaIdpk,
                VsaVehicleRegisterationNumberIdfk = v.VsaVehicleRegisterationNumberIdfk,
                VsaSimvendorIdfk = v.VsaSimvendorIdfk,
                VsaMobileNumber = v.VsaMobileNumber,
                VsaTrackerVendorIdfk = v.VsaTrackerVendorIdfk,
                VsaTrackerUrlIdfk = v.VsaTrackerUrlIdfk,
                VsaStartDate = v.VsaStartDate,
                VsaEndDate = v.VsaEndDate,
                VsaActive = v.VsaActive,
                VsaRemarks = v.VsaRemarks
            });
        }
        //public async Task<ActionResult<TblVehicleSimCardAssignment>> GetTblVehicleSimCardAssignment(int id)
        //{
        //    var tblVehicleSimCardAssignment = await _context.TblVehicleSimCardAssignments.FindAsync(id);

        //    if (tblVehicleSimCardAssignment == null)
        //    {
        //        return NotFound();
        //    }

        //    return tblVehicleSimCardAssignment;
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblVehicleSimCardAssignment(int id, [FromBody] UpdateVehicleSimAssignmentDto dto)
        {
            var entity = await _context.TblVehicleSimCardAssignments.FindAsync(id);

            if (entity == null)
                return NotFound();

            entity.VsaVehicleRegisterationNumberIdfk = dto.VsaVehicleRegisterationNumberIdfk;
            entity.VsaSimvendorIdfk = dto.VsaSimvendorIdfk;
            entity.VsaMobileNumber = dto.VsaMobileNumber;
            entity.VsaTrackerVendorIdfk = dto.VsaTrackerVendorIdfk;
            entity.VsaTrackerUrlIdfk = dto.VsaTrackerUrlIdfk;
            entity.VsaStartDate = dto.VsaStartDate;
            entity.VsaEndDate = dto.VsaEndDate;
            entity.VsaActive = dto.VsaActive;
            entity.VsaRemarks = dto.VsaRemarks;
            Console.WriteLine("tstts", dto);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        //public async Task<IActionResult> PutTblVehicleSimCardAssignment(int id, TblVehicleSimCardAssignment tblVehicleSimCardAssignment)
        //{
        //    if (id != tblVehicleSimCardAssignment.VsaIdpk)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(tblVehicleSimCardAssignment).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!TblVehicleSimCardAssignmentExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        [HttpPost]
        public async Task<ActionResult<TblVehicleSimCardAssignment>> Post([FromBody] CreateVehicleSimAssignmentDto dto)
        {
            var entity = new TblVehicleSimCardAssignment
            {
                VsaVehicleRegisterationNumberIdfk = dto.VsaVehicleRegisterationNumberIdfk,
                VsaSimvendorIdfk = dto.VsaSimvendorIdfk,
                VsaMobileNumber = dto.VsaMobileNumber,
                VsaTrackerVendorIdfk = dto.VsaTrackerVendorIdfk,
                VsaTrackerUrlIdfk = dto.VsaTrackerUrlIdfk,
                VsaStartDate = dto.VsaStartDate,
                VsaEndDate = dto.VsaEndDate,
                VsaActive = dto.VsaActive,
                VsaRemarks = dto.VsaRemarks
            };

            _context.TblVehicleSimCardAssignments.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTblVehicleSimCardAssignment),
                new { id = entity.VsaIdpk }, entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblVehicleSimCardAssignment(int id)
        {
            var tblVehicleSimCardAssignment = await _context.TblVehicleSimCardAssignments.FindAsync(id);
            if (tblVehicleSimCardAssignment == null)
            {
                return NotFound();
            }

            _context.TblVehicleSimCardAssignments.Remove(tblVehicleSimCardAssignment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TblVehicleSimCardAssignmentExists(int id)
        {
            return _context.TblVehicleSimCardAssignments.Any(e => e.VsaIdpk == id);
        }
    }
}

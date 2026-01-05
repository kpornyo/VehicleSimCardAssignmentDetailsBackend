using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VehicleSimCardAssignmentDetailsBackend.Data;
using VehicleSimCardAssignmentDetailsBackend.DTOs;
using VehicleSimCardAssignmentDetailsBackend.Models;
using VehicleSimCardAssignmentDetailsBackend.Service;

namespace VehicleSimCardAssignmentDetailsBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TblGenUserAccountsController : ControllerBase
    {
        private readonly VehicleSimCardAssignContext _context;
        private readonly JwtService _jwtService;

        public TblGenUserAccountsController(VehicleSimCardAssignContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblGenUserAccount>>> GetTblGenUserAccounts()
        {
            return await _context.TblGenUserAccounts.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TblGenUserAccount>> GetTblGenUserAccount(int id)
        {
            var tblGenUserAccount = await _context.TblGenUserAccounts.FindAsync(id);

            if (tblGenUserAccount == null)
            {
                return NotFound();
            }

            return tblGenUserAccount;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTblGenUserAccount(int id, TblGenUserAccount tblGenUserAccount)
        {
            if (id != tblGenUserAccount.UsaIdpk)
            {
                return BadRequest();
            }

            _context.Entry(tblGenUserAccount).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblGenUserAccountExists(id))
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
        public async Task<ActionResult<TblGenUserAccount>> PostTblGenUserAccount(TblGenUserAccount tblGenUserAccount)
        {
            _context.TblGenUserAccounts.Add(tblGenUserAccount);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTblGenUserAccount", new { id = tblGenUserAccount.UsaIdpk }, tblGenUserAccount);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.TblGenUserAccounts
                .FirstOrDefaultAsync(u => u.UsaUserName == dto.UserName);

            if (user == null)
                return Unauthorized("Invalid credentials");
            



            // TODO: Verify password hash here

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                userName = user.UsaUserName,
                UsaRole = new[] { user.UsaRole }
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTblGenUserAccount(int id)
        {
            var tblGenUserAccount = await _context.TblGenUserAccounts.FindAsync(id);
            if (tblGenUserAccount == null)
            {
                return NotFound();
            }

            _context.TblGenUserAccounts.Remove(tblGenUserAccount);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TblGenUserAccountExists(int id)
        {
            return _context.TblGenUserAccounts.Any(e => e.UsaIdpk == id);
        }
    }
}

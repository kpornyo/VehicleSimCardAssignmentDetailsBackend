using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class TblGenUserAccount
{
    public int UsaIdpk { get; set; }

    public string? UsaUserName { get; set; }

    public string? UsaPassword { get; set; }

    public bool? UsaActive { get; set; }

    public string? UsaRole { get; set; }

    public DateTime? UsaStartDate { get; set; }

    public DateTime? UsaEndDate { get; set; }

    public DateTime? UsaCreationDate { get; set; }
}


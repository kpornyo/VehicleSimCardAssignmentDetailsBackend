using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class VwVehicleSimCardAssignment
{
    public int? VsaIDpk { get; set; }
    public string? VrnName { get; set; }

    public string? VsaMobileNumber { get; set; }

    public string? SvdName { get; set; }

    public string? TrkVendor { get; set; }

    public string? TrkUrl { get; set; }

    public DateTime? VsaStartDate { get; set; }

    public DateTime? VsaEndDate { get; set; }

    public bool? VsaActive { get; set; }

    public string? VsaRemarks { get; set; }
}

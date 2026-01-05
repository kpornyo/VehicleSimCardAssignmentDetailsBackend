using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class TblVehicleSimCardAssignment
{
    public int VsaIdpk { get; set; }

    public int? VsaVehicleRegisterationNumberIdfk { get; set; }

    public string? VsaMobileNumber { get; set; }

    public int? VsaSimvendorIdfk { get; set; }

    public int? VsaTrackerVendorIdfk { get; set; }

    public int? VsaTrackerUrlIdfk { get; set; }

    public DateTime? VsaStartDate { get; set; }

    public DateTime? VsaEndDate { get; set; }

    public bool? VsaActive { get; set; }

    public string? VsaRemarks { get; set; }

    public int? VsaCreatedByUserIdfk { get; set; }

    public DateTime? VsaCreationDate { get; set; }
}

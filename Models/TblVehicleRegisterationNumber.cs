using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class TblVehicleRegisterationNumber
{
    public int VrnIdpk { get; set; }

    public string? VrnName { get; set; }

    public string? VrnShortName { get; set; }

    public bool? VrnActive { get; set; }

    public int? VrnCreatedByUserIdfk { get; set; }

    public DateTime? VrnCreationDate { get; set; }
}

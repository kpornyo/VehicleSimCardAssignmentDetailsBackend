using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class TblSimVendor
{
    public int SvdIdpk { get; set; }

    public string? SvdName { get; set; }

    public string? SvdShortName { get; set; }

    public bool? SvdActive { get; set; }

    public int? SvdCreatedByUserIdfk { get; set; }

    public DateTime? SvdCreationDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace VehicleSimCardAssignmentDetailsBackend.Models;

public partial class TblTracker
{
    public int TrkIdpk { get; set; }

    public string? TrkName { get; set; }

    public string? TrkShortName { get; set; }

    public string? TrkModel { get; set; }

    public bool? TrkActive { get; set; }

    public string? TrkUrl { get; set; }

    public string? TrkVendor { get; set; }

    public int? TrkCreatedByUserIdfk { get; set; }

    public DateTime? TrkCreationDate { get; set; }
}

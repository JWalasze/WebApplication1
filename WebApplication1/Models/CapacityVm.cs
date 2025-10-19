// Models/CapacityVm.cs
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

public class CapacityVm
{
    public string? SelectedCapacity { get; set; }
    public List<SelectListItem> Capacities { get; set; } = new();
}

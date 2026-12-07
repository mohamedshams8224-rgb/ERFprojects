using System;
using System.Collections.Generic;

namespace LINQAPP.Models;

public partial class Log
{
    public int LogId { get; set; }

    public string? Message { get; set; }

    public DateTime? CreatedAt { get; set; }
}

using System;
using System.Collections.Generic;

namespace WebVanPhongPham.Models;

public partial class LeaveMessage
{
    public int LeaveMessageId { get; set; }

    public string LeaveMessageYourMessage { get; set; } = null!;

    public int CustomerId { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}

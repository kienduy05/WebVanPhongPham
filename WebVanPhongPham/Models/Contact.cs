using System;
using System.Collections.Generic;

namespace WebVanPhongPham.Models;

public partial class Contact
{
    public int ContactId { get; set; }

    public string ContactTitle { get; set; } = null!;

    public string ContactContent { get; set; } = null!;

    public string? ContactIcon { get; set; }
}

using System;
using System.Collections.Generic;

namespace WebVanPhongPham.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public decimal? OrderTotalPrice { get; set; }

    public DateTime? OrderCreatedDate { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<OrdersDetail> OrdersDetails { get; set; } = new List<OrdersDetail>();
}

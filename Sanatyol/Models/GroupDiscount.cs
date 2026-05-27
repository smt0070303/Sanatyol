using System;
using System.Collections.Generic;

namespace Sanatyol.Models;

public partial class GroupDiscount
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public string DiscountCode { get; set; } = null!;

    public DateTime ExpiryDate { get; set; }

    public bool IsCompleted { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<DiscountParticipant> DiscountParticipants { get; set; } = new List<DiscountParticipant>();

    public virtual Product? Product { get; set; }
}

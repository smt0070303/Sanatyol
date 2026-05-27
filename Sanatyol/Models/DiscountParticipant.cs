using System;
using System.Collections.Generic;

namespace Sanatyol.Models;

public partial class DiscountParticipant
{
    public int Id { get; set; }

    public int? GroupDiscountId { get; set; }

    public int UserId { get; set; }

    public DateTime? JoinedAt { get; set; }

    public virtual GroupDiscount? GroupDiscount { get; set; }
}

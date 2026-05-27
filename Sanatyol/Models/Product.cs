using System;
using System.Collections.Generic;

namespace Sanatyol.Models;

public partial class Product
{
    public int Id { get; set; }

    public int? CategoryId { get; set; }

    public string ArtistName { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? ImageUrl { get; set; }
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string DigitalFileUrl { get; set; } = null!;

   
    public DateTime? CreatedAt { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<GroupDiscount> GroupDiscounts { get; set; } = new List<GroupDiscount>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models;

public sealed class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, 999999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public int Stock { get; set; }
}


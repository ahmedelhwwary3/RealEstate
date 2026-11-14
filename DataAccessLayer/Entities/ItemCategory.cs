using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ItemCategory
{
    public int ItemCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public enRecordStatus Status { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}

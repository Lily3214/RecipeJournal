using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeJournal.Models;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
}

using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeJournal.Models;

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;
}

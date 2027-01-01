using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeJournal.Models;

public class RecipeEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RecipeId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateOnly Date { get; set; } =
        DateOnly.FromDateTime(DateTime.Now);

    public string Ingredients { get; set; } = string.Empty;

    public string Instructions { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public int? Rating { get; set; }
}

using System;
using System.Collections.Generic;

namespace NorthwindMyApi.Application.Models;


public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}

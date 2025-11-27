using System;
using System.Collections.Generic;

namespace TZLProductCategory.Database.AppDbContext;

public partial class SalesProduct
{
    public int SaleId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }
}

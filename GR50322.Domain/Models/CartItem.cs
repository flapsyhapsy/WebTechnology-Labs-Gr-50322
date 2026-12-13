using GR50322.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.Domain.Models
{
    public class CartItem
    {
        public Pizza Item { get; set; }
        public int Qty { get; set; }
    }
}

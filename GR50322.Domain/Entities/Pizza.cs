using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GR50322.Domain.Entities
{
    public class Pizza
    {
        public int Id { get; set; } // id пиццы
        public string Name { get; set; } // название пицыы
        public string Description { get; set; } // описание состава пицыы
        public double Price { get; set; } // стоимость пицыы
        public string? Image { get; set; } // путь к изображению пиццы
                                           // Навигационные свойства
        /// <summary>
        /// пиццерия (например, доминос, додо, пицца-лисица и т.д.)
        /// </summary>

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

    }
}

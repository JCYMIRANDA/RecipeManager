using System;

namespace RecipeManager.BL
{
    public class Ingredient
    {
        private double _quantity;

        public string Name { get; set; } = string.Empty;

        public double Quantity
        {
            get => _quantity;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Quantity), "Quantity must be a positive number.");
                }

                _quantity = value;
            }
        }

        public string Unit { get; set; } = string.Empty;

        public Ingredient()
        {
            _quantity = 1;
        }

        public Ingredient(string name, double quantity, string unit)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Quantity = quantity;
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
        }

        public override string ToString()
        {
            return $"- {Quantity} {Unit} of {Name}";
        }
    }
}
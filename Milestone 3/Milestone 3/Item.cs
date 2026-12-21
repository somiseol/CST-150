/*
 * Somi Seol
 * CST-150
 * Milestone_3
 * 20261220
 */

namespace Milestone_3
{
    public class Item
    {
        public string Name { get; set; }
        public decimal Cost { get; set; }  // clamp to 0?
        public int Quantity { get; set; }  // clamp to 0?

        public Item(string name, decimal cost, int quantity)
        {
            Name = name;
            Cost = cost;
            Quantity = quantity;
        }
    }
}
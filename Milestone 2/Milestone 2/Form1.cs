/*
 * Somi Seol
 * CST-150
 * Milestone 2
 * 20261213
 */

using static System.Net.Mime.MediaTypeNames;

namespace Milestone_2
{
    public partial class Form1 : Form
    {
        // list of items
        private List<Item> inventory = new List<Item>();
        public Form1()
        {
            InitializeComponent();

            // hard-coded items
            inventory.Add(new Item("Apple", 99.99m, 1000));
            inventory.Add(new Item("Orange", 129.99m, 2));
        }

        // inventory visible when button is clicked
        private void BtnDisplayInventory_Click(object sender, EventArgs e)
        {
            string inventoryText = "";

            foreach (Item item in inventory)  // foreach (elem : arr)
            { 
                inventoryText += $"{item.Name} ({item.Quantity}): {item.Cost:C}\n";
            }
            lblInventory.Text = inventoryText;
            lblInventory.Visible = true;  // make lbl visible on btn click
        }
    }
}

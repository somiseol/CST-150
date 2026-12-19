/*
 * Somi Seol
 * CST-150
 * Milestone_3
 * 20261213
 */

using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Milestone_3
{
    public partial class Form1 : Form
    {
        // list of items
        private List<Item> inventory = new List<Item>();
        public Form1()
        {
            InitializeComponent();
            lblInventory.Text = "";

            // read from file
            string[] lines = Array.Empty<string>();  // default, empty if file not found err

            try
            {
                lines = File.ReadAllLines("Data\\Inventory.txt");
            }
            catch (FileNotFoundException)  // file not found
            {
                BtnDisplayInventory.Visible = false;
                lblInventory.Visible = true;
                lblInventory.Text = "'Inventory.txt' file not found";
            }

            foreach (string line in lines)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(line)) { continue; }  // skip blank lines

                    // read item properties
                    string[] itemProperties = line.Split(',');
                    string itemName = itemProperties[0];
                    decimal itemPrice = decimal.Parse(itemProperties[1]);
                    int itemQuantity = int.Parse(itemProperties[2]);

                    // create + add item
                    inventory.Add(new Item(itemName, itemPrice, itemQuantity));
                }
                catch (IndexOutOfRangeException)  // missing item properties
                {
                    lblInventory.Text += $"inventory file error: missing properties\n";
                }
                catch (FormatException)  // wrong format (e.g. int vs str)
                {
                    lblInventory.Text += $"inventory file error: values formatting\n";
                }
            }
        }

        // inventory visible when button is clicked
        private void BtnDisplayInventory_Click(object sender, EventArgs e)
        {
            string inventoryText = "";

            foreach (Item item in inventory)  // foreach (elem : arr)
            {
                inventoryText += $"{item.Name} ({item.Quantity}): {item.Cost:C}\n";
            }
            lblInventory.Text += inventoryText;
            lblInventory.Visible = true;  // make lbl visible on btn click
        }
    }
}

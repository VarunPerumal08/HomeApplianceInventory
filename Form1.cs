using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HomeApplianceInventory
{
    public partial class Form1 : Form
    {
        private Dictionary<int, Product> inventory = new Dictionary<int, Product>();
        private bool sortAscending = true;

        public Form1()
        {
            InitializeComponent();

            // Initialize DataGridView columns
            dgvProducts.Columns.Add("ProductID", "Product ID");
            dgvProducts.Columns.Add("Name", "Name");
            dgvProducts.Columns.Add("Price", "Price (R)");
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Load sample data
            LoadSampleProducts();
            DisplayInventory();

            // Add hover effects
            AddHoverEffects();

            // Assign button click events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            btnSortPrice.Click += btnSortPrice_Click;
        }

        private void LoadSampleProducts()
        {
            inventory.Clear();
            inventory.Add(101, new Product("Microwave", 2500));
            inventory.Add(102, new Product("Refrigerator", 8500));
            inventory.Add(103, new Product("Blender", 750));
            inventory.Add(104, new Product("Washing Machine", 9000));
            inventory.Add(105, new Product("Dishwasher", 7000));
            inventory.Add(106, new Product("Electric Kettle", 350));
            inventory.Add(107, new Product("Vacuum Cleaner", 1200));
            inventory.Add(108, new Product("Air Fryer", 1500));
            inventory.Add(109, new Product("Toaster", 400));
            inventory.Add(110, new Product("Ceiling Fan", 1800));
        }

        private void DisplayInventory(Dictionary<int, Product> customInventory = null)
        {
            dgvProducts.Rows.Clear();
            var source = customInventory ?? inventory;

            foreach (var kvp in source)
            {
                int rowIndex = dgvProducts.Rows.Add(kvp.Key, kvp.Value.Name, kvp.Value.Price);
                SetRowColor(rowIndex, kvp.Value.Price);
            }
        }

        private void SetRowColor(int rowIndex, decimal price)
        {
            if (price < 1000)
                dgvProducts.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
            else if (price <= 5000)
                dgvProducts.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
            else
                dgvProducts.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
        }

        private void AddHoverEffects()
        {
            foreach (Control ctrl in panel2.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(btn.BackColor);
                    btn.MouseLeave += (s, e) => btn.BackColor = Color.MediumSlateBlue;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtProductID.Text, out int id) && decimal.TryParse(txtPrice.Text, out decimal price))
            {
                if (!inventory.ContainsKey(id))
                {
                    inventory.Add(id, new Product(txtName.Text, price));
                    DisplayInventory();
                    MessageBox.Show("Product added successfully!");
                    ClearInputs();
                }
                else MessageBox.Show("Product ID already exists.");
            }
            else MessageBox.Show("Invalid input.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtProductID.Text, out int id) && inventory.ContainsKey(id))
            {
                if (decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    inventory[id].Name = txtName.Text;
                    inventory[id].Price = price;
                    DisplayInventory();
                    MessageBox.Show("Product updated successfully!");
                    ClearInputs();
                }
                else MessageBox.Show("Invalid price.");
            }
            else MessageBox.Show("Product ID not found.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtProductID.Text, out int id) && inventory.ContainsKey(id))
            {
                inventory.Remove(id);
                DisplayInventory();
                MessageBox.Show("Product deleted successfully!");
                ClearInputs();
            }
            else MessageBox.Show("Product ID not found.");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtName.Text.Trim().ToLower();
            Dictionary<int, Product> results = new Dictionary<int, Product>();

            if (!string.IsNullOrEmpty(txtProductID.Text) && int.TryParse(txtProductID.Text, out int id))
            {
                if (inventory.ContainsKey(id)) results.Add(id, inventory[id]);
            }
            else if (!string.IsNullOrEmpty(searchName))
            {
                foreach (var kvp in inventory)
                    if (kvp.Value.Name.ToLower().Contains(searchName)) results.Add(kvp.Key, kvp.Value);
            }

            if (results.Count > 0) DisplayInventory(results);
            else MessageBox.Show("No products found.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            DisplayInventory();
        }

        private void btnSortPrice_Click(object sender, EventArgs e)
        {
            var sorted = sortAscending
                ? inventory.OrderBy(k => k.Value.Price).ToDictionary(k => k.Key, k => k.Value)
                : inventory.OrderByDescending(k => k.Value.Price).ToDictionary(k => k.Key, k => k.Value);

            sortAscending = !sortAscending;
            DisplayInventory(sorted);
        }

        private void ClearInputs()
        {
            txtProductID.Clear();
            txtName.Clear();
            txtPrice.Clear();
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Product(string name, decimal price) { Name = name; Price = price; }
    }
}

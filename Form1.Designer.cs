using System.Drawing;
using System.Windows.Forms;

namespace HomeApplianceInventory
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSortPrice;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblProductID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSortPrice = new System.Windows.Forms.Button();

            // --- Form ---
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Text = "Home Appliance Inventory System";

            // --- DataGridView ---
            this.dgvProducts.Location = new System.Drawing.Point(10, 150);
            this.dgvProducts.Size = new System.Drawing.Size(780, 330);
            this.dgvProducts.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvProducts.GridColor = System.Drawing.Color.LightGray;
            this.dgvProducts.RowTemplate.Height = 30;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // --- Panel1 for labels & inputs ---
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Size = new System.Drawing.Size(780, 50);
            this.panel1.BackColor = System.Drawing.Color.LightSteelBlue;

            // Labels
            this.lblProductID.Text = "Product ID";
            this.lblProductID.Location = new System.Drawing.Point(10, 15);
            this.lblProductID.Size = new System.Drawing.Size(70, 22); // width enough to fit text

            this.lblName.Text = "Name";
            this.lblName.Location = new System.Drawing.Point(200, 15);
            this.lblName.Size = new System.Drawing.Size(50, 22);

            this.lblPrice.Text = "Price (R)";
            this.lblPrice.Location = new System.Drawing.Point(450, 15);
            this.lblPrice.Size = new System.Drawing.Size(60, 22);

            // TextBoxes
            this.txtProductID.Location = new System.Drawing.Point(85, 12);
            this.txtProductID.Size = new System.Drawing.Size(100, 22);

            this.txtName.Location = new System.Drawing.Point(255, 12);
            this.txtName.Size = new System.Drawing.Size(180, 22);

            this.txtPrice.Location = new System.Drawing.Point(520, 12);
            this.txtPrice.Size = new System.Drawing.Size(100, 22);


            // Add controls to panel1
            this.panel1.Controls.Add(lblProductID);
            this.panel1.Controls.Add(lblName);
            this.panel1.Controls.Add(lblPrice);
            this.panel1.Controls.Add(txtProductID);
            this.panel1.Controls.Add(txtName);
            this.panel1.Controls.Add(txtPrice);

            // --- Panel2 for buttons ---
            this.panel2.Location = new System.Drawing.Point(10, 70);
            this.panel2.Size = new System.Drawing.Size(780, 60);
            this.panel2.BackColor = System.Drawing.Color.LightGray;

            // Buttons
            this.btnAdd.Text = "Add"; this.btnAdd.Size = new System.Drawing.Size(100, 30); this.btnAdd.Location = new System.Drawing.Point(0, 15);
            this.btnUpdate.Text = "Update"; this.btnUpdate.Size = new System.Drawing.Size(100, 30); this.btnUpdate.Location = new System.Drawing.Point(110, 15);
            this.btnDelete.Text = "Delete"; this.btnDelete.Size = new System.Drawing.Size(100, 30); this.btnDelete.Location = new System.Drawing.Point(220, 15);
            this.btnSearch.Text = "Search"; this.btnSearch.Size = new System.Drawing.Size(100, 30); this.btnSearch.Location = new System.Drawing.Point(330, 15);
            this.btnClear.Text = "Clear"; this.btnClear.Size = new System.Drawing.Size(100, 30); this.btnClear.Location = new System.Drawing.Point(440, 15);
            this.btnSortPrice.Text = "Sort by Price"; this.btnSortPrice.Size = new System.Drawing.Size(120, 30); this.btnSortPrice.Location = new System.Drawing.Point(550, 15);

            // Style buttons
            foreach (var btn in new Button[] { btnAdd, btnUpdate, btnDelete, btnSearch, btnClear, btnSortPrice })
            {
                btn.BackColor = Color.MediumSlateBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
            }

            // Add buttons to panel2
            this.panel2.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnSearch, btnClear, btnSortPrice });

            // --- Add controls to form ---
            this.Controls.Add(panel1);
            this.Controls.Add(panel2);
            this.Controls.Add(dgvProducts);
        }
    }
}

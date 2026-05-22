namespace OrderAndDeliverySystem.Forms
{
    partial class InventoryControllerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblRankedProducts = new Label();
            txtRankedProducts = new TextBox();
            lblRestockFrequency = new Label();
            txtRestockFrequency = new TextBox();
            lblCurrentStockSummary = new Label();
            txtCurrentStockSummary = new TextBox();
            lblStoreLocations = new Label();
            txtStoreLocations = new TextBox();
            btnGenerateReport = new Button();
            lblOutput = new Label();
            rtbOutput = new RichTextBox();
            cbRankedProducts = new CheckBox();
            cbRestockFrequency = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(208, 30);
            label1.TabIndex = 0;
            label1.Text = "Inventory Controller";
            // 
            // lblRankedProducts
            // 
            lblRankedProducts.AutoSize = true;
            lblRankedProducts.Font = new Font("Segoe UI", 10F);
            lblRankedProducts.Location = new Point(12, 140);
            lblRankedProducts.Name = "lblRankedProducts";
            lblRankedProducts.Size = new Size(115, 19);
            lblRankedProducts.TabIndex = 1;
            lblRankedProducts.Text = "Ranked Products:";
            // 
            // txtRankedProducts
            // 
            txtRankedProducts.Location = new Point(200, 140);
            txtRankedProducts.Name = "txtRankedProducts";
            txtRankedProducts.Size = new Size(440, 23);
            txtRankedProducts.TabIndex = 2;
            // 
            // lblRestockFrequency
            // 
            lblRestockFrequency.AutoSize = true;
            lblRestockFrequency.Font = new Font("Segoe UI", 10F);
            lblRestockFrequency.Location = new Point(12, 179);
            lblRestockFrequency.Name = "lblRestockFrequency";
            lblRestockFrequency.Size = new Size(126, 19);
            lblRestockFrequency.TabIndex = 3;
            lblRestockFrequency.Text = "Restock Frequency:";
            // 
            // txtRestockFrequency
            // 
            txtRestockFrequency.Location = new Point(200, 179);
            txtRestockFrequency.Name = "txtRestockFrequency";
            txtRestockFrequency.Size = new Size(440, 23);
            txtRestockFrequency.TabIndex = 4;
            // 
            // lblCurrentStockSummary
            // 
            lblCurrentStockSummary.AutoSize = true;
            lblCurrentStockSummary.Font = new Font("Segoe UI", 10F);
            lblCurrentStockSummary.Location = new Point(12, 62);
            lblCurrentStockSummary.Name = "lblCurrentStockSummary";
            lblCurrentStockSummary.Size = new Size(158, 19);
            lblCurrentStockSummary.TabIndex = 5;
            lblCurrentStockSummary.Text = "Current Stock Summary:";
            // 
            // txtCurrentStockSummary
            // 
            txtCurrentStockSummary.Location = new Point(200, 62);
            txtCurrentStockSummary.Name = "txtCurrentStockSummary";
            txtCurrentStockSummary.Size = new Size(440, 23);
            txtCurrentStockSummary.TabIndex = 6;
            // 
            // lblStoreLocations
            // 
            lblStoreLocations.AutoSize = true;
            lblStoreLocations.Font = new Font("Segoe UI", 10F);
            lblStoreLocations.Location = new Point(12, 103);
            lblStoreLocations.Name = "lblStoreLocations";
            lblStoreLocations.Size = new Size(106, 19);
            lblStoreLocations.TabIndex = 7;
            lblStoreLocations.Text = "Store Locations:";
            // 
            // txtStoreLocations
            // 
            txtStoreLocations.Location = new Point(200, 99);
            txtStoreLocations.Name = "txtStoreLocations";
            txtStoreLocations.Size = new Size(440, 23);
            txtStoreLocations.TabIndex = 8;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = SystemColors.ActiveBorder;
            btnGenerateReport.Location = new Point(622, 234);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(150, 34);
            btnGenerateReport.TabIndex = 11;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Font = new Font("Segoe UI", 10F);
            lblOutput.Location = new Point(12, 234);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(170, 19);
            lblOutput.TabIndex = 13;
            lblOutput.Text = "Generated Report Output:";
            // 
            // rtbOutput
            // 
            rtbOutput.BackColor = SystemColors.ControlLight;
            rtbOutput.Font = new Font("Consolas", 10F);
            rtbOutput.Location = new Point(12, 274);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.ReadOnly = true;
            rtbOutput.Size = new Size(760, 161);
            rtbOutput.TabIndex = 14;
            rtbOutput.Text = "";
            // 
            // cbRankedProducts
            // 
            cbRankedProducts.AutoSize = true;
            cbRankedProducts.Location = new Point(653, 143);
            cbRankedProducts.Name = "cbRankedProducts";
            cbRankedProducts.Size = new Size(65, 19);
            cbRankedProducts.TabIndex = 15;
            cbRankedProducts.Text = "Include";
            cbRankedProducts.UseVisualStyleBackColor = true;
            // 
            // cbRestockFrequency
            // 
            cbRestockFrequency.AutoSize = true;
            cbRestockFrequency.Location = new Point(653, 183);
            cbRestockFrequency.Name = "cbRestockFrequency";
            cbRestockFrequency.Size = new Size(65, 19);
            cbRestockFrequency.TabIndex = 16;
            cbRestockFrequency.Text = "Include";
            cbRestockFrequency.UseVisualStyleBackColor = true;
            // 
            // InventoryControllerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbRestockFrequency);
            Controls.Add(cbRankedProducts);
            Controls.Add(rtbOutput);
            Controls.Add(lblOutput);
            Controls.Add(btnGenerateReport);
            Controls.Add(txtStoreLocations);
            Controls.Add(lblStoreLocations);
            Controls.Add(txtCurrentStockSummary);
            Controls.Add(lblCurrentStockSummary);
            Controls.Add(txtRestockFrequency);
            Controls.Add(lblRestockFrequency);
            Controls.Add(txtRankedProducts);
            Controls.Add(lblRankedProducts);
            Controls.Add(label1);
            Name = "InventoryControllerForm";
            Text = "InventoryControllerForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblRankedProducts;
        private TextBox txtRankedProducts;
        private Label lblRestockFrequency;
        private TextBox txtRestockFrequency;
        private Label lblCurrentStockSummary;
        private TextBox txtCurrentStockSummary;
        private Label lblStoreLocations;
        private TextBox txtStoreLocations;
        private Button btnGenerateReport;
        private Label lblOutput;
        private RichTextBox rtbOutput;
        private CheckBox cbRankedProducts;
        private CheckBox cbRestockFrequency;
    }
}
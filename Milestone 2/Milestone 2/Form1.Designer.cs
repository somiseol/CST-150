/*
 * Somi Seol
 * CST-150
 * Milestone 2
 * 20261213
 */

namespace Milestone_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnDisplayInventory = new Button();
            lblInventory = new Label();
            SuspendLayout();
            // 
            // BtnDisplayInventory
            // 
            BtnDisplayInventory.Location = new Point(12, 12);
            BtnDisplayInventory.Name = "BtnDisplayInventory";
            BtnDisplayInventory.Size = new Size(108, 23);
            BtnDisplayInventory.TabIndex = 3;
            BtnDisplayInventory.Text = "display inventory";
            BtnDisplayInventory.UseVisualStyleBackColor = true;
            BtnDisplayInventory.Click += BtnDisplayInventory_Click;  // handler
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(12, 38);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(57, 15);
            lblInventory.TabIndex = 4;
            lblInventory.Text = "inventory";
            lblInventory.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(493, 250);
            Controls.Add(lblInventory);
            Controls.Add(BtnDisplayInventory);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button BtnDisplayInventory;
        private Label lblInventory;
    }
}

namespace AppCNPM.GUI.Employee
{
    partial class ChangeRoleEmployee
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
            panel1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            cbbEm = new ComboBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(658, 64);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.RoyalBlue;
            label1.Font = new Font("Segoe UI", 13F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(37, 16);
            label1.Name = "label1";
            label1.Size = new Size(554, 30);
            label1.TabIndex = 3;
            label1.Text = "Vui lòng chọn nhân viên khác để quản lý các khách hàng";
            // 
            // button1
            // 
            button1.Location = new Point(527, 127);
            button1.Name = "button1";
            button1.Size = new Size(143, 43);
            button1.TabIndex = 5;
            button1.Text = "Xác Nhận";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // cbbEm
            // 
            cbbEm.BackColor = Color.WhiteSmoke;
            cbbEm.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbEm.Font = new Font("Segoe UI", 15F);
            cbbEm.FormattingEnabled = true;
            cbbEm.Location = new Point(12, 127);
            cbbEm.Name = "cbbEm";
            cbbEm.Size = new Size(484, 43);
            cbbEm.TabIndex = 4;
            // 
            // ChangeRoleEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(681, 183);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(cbbEm);
            Name = "ChangeRoleEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ChangeRoleEmployee";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button1;
        private ComboBox cbbEm;
    }
}
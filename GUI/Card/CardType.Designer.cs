namespace AppCNPM.GUI.Card
{
    partial class CardType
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
            btnAddCard = new Button();
            pnlCard = new Panel();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // btnAddCard
            // 
            btnAddCard.BackColor = Color.RoyalBlue;
            btnAddCard.FlatStyle = FlatStyle.Flat;
            btnAddCard.Font = new Font("Segoe UI", 12F);
            btnAddCard.ForeColor = Color.White;
            btnAddCard.Location = new Point(27, 71);
            btnAddCard.Name = "btnAddCard";
            btnAddCard.Size = new Size(142, 43);
            btnAddCard.TabIndex = 82;
            btnAddCard.Text = "Thêm";
            btnAddCard.UseVisualStyleBackColor = false;
            btnAddCard.Click += btnAddCard_Click;
            // 
            // pnlCard
            // 
            pnlCard.AutoScroll = true;
            pnlCard.BackColor = Color.Lavender;
            pnlCard.Location = new Point(27, 136);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1058, 560);
            pnlCard.TabIndex = 83;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(30, 18);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(169, 50);
            lblTitle.TabIndex = 81;
            lblTitle.Text = "Loại Thẻ";
            // 
            // CardType
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1112, 730);
            Controls.Add(btnAddCard);
            Controls.Add(pnlCard);
            Controls.Add(lblTitle);
            Name = "CardType";
            Text = "CardType";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddCard;
        private Panel pnlCard;
        private Label lblTitle;
    }
}
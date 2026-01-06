using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AppCNPM.GUI.Card
{

    public partial class CardType : Form
    {

        private int nextCardTop = 5; // Vị trí dọc của panel thẻ tiếp theo
        private int cardWidth = 340; // Chiều rộng của panel thẻ
        private int cardHeight = 300; // Chiều cao của panel thẻ
        private string username;
        private string role;
        private LinkedList<DTO.Card> ListCard;
        public CardType(string username, string role)
        { 
            InitializeComponent();
            this.username = username;
            this.role = role;
            if (role != "Quản Lý")
            {
                btnAddCard.Visible = false;
            }
            LoadData();
        }
        private void LoadData()
        {
            pnlCard.Controls.Clear();
            nextCardTop = 5;
            ListCard = DAO.Card.getTypeCardOnDB();
            for (int i = 0;i<ListCard.Count;i++)
            {
                AddCardPanel(ListCard.ElementAt(i));
            }
        }
        private void AddCardPanel(DTO.Card card)
        {
            // Tạo một panel mới để chứa thông tin của thẻ
            Panel cardPanel = new Panel();
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Size = new Size(cardWidth, cardHeight);

            // Tạo các label để hiển thị thông tin thẻ
            Label label = new Label();
            label.Text = card.Type;
            label.AutoSize = true;
            label.Font = new Font(label.Font.FontFamily, 15f, FontStyle.Bold); // Thay đổi font và kích thước văn bản
            label.TextAlign = ContentAlignment.MiddleCenter; // Canh giữa văn bản theo cả hai chiều

            // Thêm các label vào panel thẻ
            cardPanel.Controls.Add(label);
            cardPanel.Tag = card.Type;
            cardPanel.Click += (sender, e) => { Panel_Click(sender, e, card); };
            
            // Thiết lập vị trí label
            label.Location = new Point((cardPanel.Width - label.Width) / 2, cardPanel.Height - label.Height - 30); // Căn giữa theo chiều ngang
            label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;


            // Tính toán vị trí dựa trên số lượng panel hiện tại
            int panelIndex = pnlCard.Controls.Count;
            int rowIndex = panelIndex / 3; // Chia 3 panel trên mỗi hàng
            int columnIndex = panelIndex % 3; // Chỉ số cột của panel trong hàng

            int x = 10 + columnIndex * (cardWidth + 10);
            int y = 5 + rowIndex * (cardHeight + 10);

            cardPanel.Location = new Point(x, y);
            pnlCard.Controls.Add(cardPanel);

        }
        private void Panel_Click(object sender, EventArgs e, DTO.Card card)
        {
            GUI.Card.CardTypeDetail frm = new GUI.Card.CardTypeDetail(card,role);
            frm.Show();
            frm.FormClosed += (sender, e) => { LoadData();  this.Show(); };
        }

        private void Frm_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnAddCard_Click(object sender, EventArgs e)
        {
            GUI.Card.NewCardType frm = new GUI.Card.NewCardType();
            frm.Closed += (sender, e) => { LoadData(); };
            frm.Show();
        }
    }
}

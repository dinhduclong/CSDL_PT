using System;
using System.Windows.Forms;

namespace ThiTracNghiemSimple
{
    public class frmMain : Form
    {
        private Label lblInfo;
        private Button btnLogout;
        private Button btnCreateAccount;

        public frmMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Màn hình chính";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 480;
            this.Height = 220;

            lblInfo = new Label
            {
                Left = 20,
                Top = 20,
                AutoSize = true,
                Text = $"User: {Program.CurrentUser} | Role: {Program.CurrentRole} | Campus: {Program.CurrentCampus}"
            };

            btnLogout = new Button
            {
                Text = "Đăng xuất",
                Left = 20,
                Top = 60,
                Width = 100
            };
            btnLogout.Click += (s, e) => this.Close();

            btnCreateAccount = new Button
            {
                Text = "Tạo tài khoản",
                Left = 140,
                Top = 60,
                Width = 120
            };
            btnCreateAccount.Click += BtnCreateAccount_Click;

            this.Controls.Add(lblInfo);
            this.Controls.Add(btnLogout);
            this.Controls.Add(btnCreateAccount);
        }

        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            if (Program.CurrentRole != "COSO" && Program.CurrentRole != "TRUONG")
            {
                MessageBox.Show("Bạn không có quyền tạo tài khoản", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var f = new frmCreateAccount())
            {
                f.ShowDialog();
            }
        }
    }
}

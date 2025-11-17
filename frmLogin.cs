using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ThiTracNghiemSimple
{
    public class frmLogin : Form
    {
        private Label lblUser;
        private Label lblPass;
        private Label lblCampus;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbCampus;
        private Button btnLogin;
        private Button btnCreateAccount;   // nút tạo tài khoản

        public frmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng nhập";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 380;
            this.Height = 260;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblUser = new Label { Text = "Tài khoản", Left = 20, Top = 20, AutoSize = true };
            txtLogin = new TextBox { Left = 110, Top = 16, Width = 230 };

            lblPass = new Label { Text = "Mật khẩu", Left = 20, Top = 60, AutoSize = true };
            txtPassword = new TextBox { Left = 110, Top = 56, Width = 230, PasswordChar = '*' };

            lblCampus = new Label { Text = "Cơ sở", Left = 20, Top = 100, AutoSize = true };
            cmbCampus = new ComboBox
            {
                Left = 110,
                Top = 96,
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCampus.Items.Add("CS1");
            cmbCampus.Items.Add("CS2");
            cmbCampus.SelectedIndex = 0;

            btnLogin = new Button { Text = "Đăng nhập", Left = 110, Top = 150, Width = 100 };
            btnLogin.Click += btnLogin_Click;

            btnCreateAccount = new Button { Text = "Tạo tài khoản", Left = 220, Top = 150, Width = 120 };
            btnCreateAccount.Click += btnCreateAccount_Click;

            this.Controls.Add(lblUser);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblCampus);
            this.Controls.Add(cmbCampus);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnCreateAccount);
        }

        // --- ĐĂNG NHẬP ---
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu");
                return;
            }

            string campus = cmbCampus.SelectedItem.ToString();

            string sql = @"
                SELECT LOGINNAME, USERNAME, ROLE
                FROM TAIKHOAN
                WHERE LOGINNAME = @LOGIN
                  AND PASSWORD  = @PASS
                  AND ACTIVE = 1";

            DataTable dt = Db.Query(sql, campus,
                new SqlParameter("@LOGIN", txtLogin.Text.Trim()),
                new SqlParameter("@PASS", txtPassword.Text.Trim()));

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                return;
            }

            Program.CurrentUser = dt.Rows[0]["USERNAME"].ToString();
            Program.CurrentRole = dt.Rows[0]["ROLE"].ToString();
            Program.CurrentCampus = campus;

            this.Hide();
            using (var f = new frmMain())
            {
                f.ShowDialog();
            }
            this.Close();
        }

        // --- MỞ FORM TẠO TÀI KHOẢN NGAY TỪ LOGIN ---
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (cmbCampus.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn cơ sở trước khi tạo tài khoản");
                return;
            }

            // Dùng cơ sở đang chọn
            Program.CurrentCampus = cmbCampus.SelectedItem.ToString();

            // Gán tạm role hiện tại là COSO để frmCreateAccount xây danh sách role
            // (nếu bạn muốn role khác thì đổi chuỗi này)
            Program.CurrentRole = "COSO";

            Program.CurrentUser = "ADMIN"; // chỉ là nhãn, không ảnh hưởng gì

            using (var f = new frmCreateAccount())
            {
                f.ShowDialog();
            }
        }
    }
}

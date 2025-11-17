using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ThiTracNghiemSimple
{
    public class frmCreateAccount : Form
    {
        private Label lblTeacher, lblRole, lblLogin, lblPass;
        private ComboBox cmbTeacher, cmbRole;
        private TextBox txtLoginName, txtPassword;
        private Button btnCreate, btnClose;

        public frmCreateAccount()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Tạo tài khoản";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 480;
            this.Height = 260;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTeacher = new Label { Text = "Giáo viên", Left = 20, Top = 20, AutoSize = true };
            cmbTeacher = new ComboBox
            {
                Left = 120,
                Top = 16,
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblRole = new Label { Text = "Role", Left = 20, Top = 60, AutoSize = true };
            cmbRole = new ComboBox
            {
                Left = 120,
                Top = 56,
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblLogin = new Label { Text = "Login Name", Left = 20, Top = 100, AutoSize = true };
            txtLoginName = new TextBox { Left = 120, Top = 96, Width = 320 };

            lblPass = new Label { Text = "Password", Left = 20, Top = 140, AutoSize = true };
            txtPassword = new TextBox { Left = 120, Top = 136, Width = 320, PasswordChar = '*' };

            btnCreate = new Button { Text = "Tạo", Left = 120, Top = 180, Width = 80 };
            btnCreate.Click += BtnCreate_Click;

            btnClose = new Button { Text = "Đóng", Left = 220, Top = 180, Width = 80 };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblTeacher, cmbTeacher,
                lblRole, cmbRole,
                lblLogin, txtLoginName,
                lblPass, txtPassword,
                btnCreate, btnClose
            });
        }

        private void LoadData()
        {
            LoadTeacherList();
            LoadRoleList();
        }

        private void LoadTeacherList()
        {
            string sql = @"
                SELECT GV.MAGV,
                       GV.HO + ' ' + GV.TEN AS HOTEN
                FROM GIAOVIEN AS GV
                WHERE GV.MAGV NOT IN (SELECT USERNAME FROM TAIKHOAN);";

            DataTable dt = Db.Query(sql, Program.CurrentCampus);
            cmbTeacher.DataSource = dt;
            cmbTeacher.DisplayMember = "HOTEN";
            cmbTeacher.ValueMember = "MAGV";

            if (dt.Rows.Count > 0)
                cmbTeacher.SelectedIndex = 0;
        }

        private void LoadRoleList()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SYMBOL");
            dt.Columns.Add("DESCRIPTION");

            if (Program.CurrentRole == "COSO")
            {
                dt.Rows.Add("GIANGVIEN", "Giảng viên");
                dt.Rows.Add("COSO", "Cơ sở");
            }
            else if (Program.CurrentRole == "TRUONG")
            {
                dt.Rows.Add("TRUONG", "Trường");
                dt.Rows.Add("COSO", "Cơ sở");
            }
            else if (Program.CurrentRole == "GIANGVIEN")
            {
                dt.Rows.Add("GIANGVIEN", "Giảng viên");
            }
            else if (Program.CurrentRole == "SINHVIEN")
            {
                dt.Rows.Add("SINHVIEN", "Sinh viên");
            }

            cmbRole.DataSource = dt;
            cmbRole.DisplayMember = "DESCRIPTION";
            cmbRole.ValueMember = "SYMBOL";

            if (dt.Rows.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cmbTeacher.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn giáo viên", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLoginName.Text))
            {
                MessageBox.Show("Nhập Login Name", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Nhập Password", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string login = txtLoginName.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string username = cmbTeacher.SelectedValue.ToString();
            string role = cmbRole.SelectedValue.ToString();

            int retCode;

            using (SqlConnection conn = Db.GetConnection(Program.CurrentCampus))
            using (SqlCommand cmd = new SqlCommand("SP_TAO_TAIKHOAN", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LOGINNAME", login);
                cmd.Parameters.AddWithValue("@PASSWORD", pass);
                cmd.Parameters.AddWithValue("@USERNAME", username);
                cmd.Parameters.AddWithValue("@ROLE", role);

                SqlParameter pRet = new SqlParameter("@RET_CODE", SqlDbType.Int);
                pRet.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pRet);

                conn.Open();
                cmd.ExecuteNonQuery();

                retCode = (int)pRet.Value;
            }

            switch (retCode)
            {
                case 0:
                    MessageBox.Show("Tạo tài khoản thành công", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTeacherList();
                    txtLoginName.Text = "";
                    txtPassword.Text = "";
                    break;
                case 1:
                    MessageBox.Show("ROLE không hợp lệ", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case 2:
                    MessageBox.Show("Login đã tồn tại", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case 3:
                    MessageBox.Show("Giáo viên này đã có tài khoản", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    MessageBox.Show("Lỗi không xác định", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}

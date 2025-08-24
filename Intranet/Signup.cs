using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;

namespace Intranet
{
    public partial class Signup : Form
    {
        private readonly string connectionString = "server=localhost;database=sheriff;uid=root;pwd=1515;";

        public Signup()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Signup_Load(object sender, EventArgs e)
        {
            // 패널 가운데 정렬
            pnlContainer.Left = (this.ClientSize.Width - pnlContainer.Width) / 2;
            pnlContainer.Top = (this.ClientSize.Height - pnlContainer.Height) / 2;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            string name = txtname.Text.Trim();
            string password = txtPassword.Text;

            // 입력값 검증
            if (string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("고유번호를 입력하세요.");
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("닉네임을 입력하세요.");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("비밀번호를 입력하세요.");
                return;
            }

            // 비밀번호 해시 (BCrypt)
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 중복 체크
                    string checkQuery = "SELECT COUNT(*) FROM users WHERE userId = @userId OR name = @name";
                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@userId", userId);
                        checkCmd.Parameters.AddWithValue("@name", name);

                        long exists = (long)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            MessageBox.Show("이미 존재하는 고유번호 또는 닉네임입니다.");
                            return;
                        }
                    }

                    // 회원가입 쿼리
                    string insertQuery = @"INSERT INTO users (UserId, Name, Password, Approved, created_at)VALUES (@userId, @name, @password, 0, NOW())";
                    using (var cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show($"가입이 완료되었습니다.\n관리자 승인이 필요합니다.");
                            Login loginForm = new Login();
                            loginForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("가입에 실패했습니다. 다시 시도하세요.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 오류: " + ex.Message);
            }
        }
    }
}

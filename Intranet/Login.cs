using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Intranet
{
    public partial class Login : Form
    {
        private readonly string connectionString = "server=localhost;database=sheriff;uid=root;pwd=1515;";

        public Login()
        {
            InitializeComponent();

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            this.Load += Login_Load;
        }

        private void Login_Load(object sender, EventArgs e)
        {
            pnlContainer.Left = (this.ClientSize.Width - pnlContainer.Width) / 2;
            pnlContainer.Top = (this.ClientSize.Height - pnlContainer.Height) / 2;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string userIdInput = txtUserId.Text.Trim();
            string passwordInput = txtPassword.Text;

            if (string.IsNullOrEmpty(userIdInput))
            {
                MessageBox.Show("고유번호를 입력하세요.");
                return;
            }
            if (string.IsNullOrEmpty(passwordInput))
            {
                MessageBox.Show("비밀번호를 입력하세요.");
                return;
            }

            try
            {
                int userIdInt = int.Parse(userIdInput);

                using var conn = new MySqlConnection(connectionString);
                conn.Open();

                string query = "SELECT userId, name, password, Role, approved FROM users WHERE userId = @userId";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", userIdInt);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    bool approved = reader.GetBoolean("approved");
                    if (!approved)
                    {
                        MessageBox.Show("관리자 승인이 필요합니다.");
                        return;
                    }

                    int dbUserId = reader.GetInt32("userId");
                    string dbName = reader.GetString("name");
                    string hashedPassword = reader.GetString("password");
                    string role = reader.GetString("Role");

                    if (BCrypt.Net.BCrypt.Verify(passwordInput, hashedPassword))
                    {
                        // ✅ 로그인 성공 → User 객체 생성
                        User loggedInUser = new User
                        {
                            UserId = dbUserId,
                            Name = dbName,
                            Role = role
                        };

                        // 세션 세팅
                        Session.SetCurrentUser(loggedInUser.UserId, loggedInUser.Name, loggedInUser.Role);
                        Session.IsRiding = false;

                        // Main 폼 열기
                        Main mainForm = new Main(loggedInUser);
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("비밀번호가 일치하지 않습니다.");
                    }
                }
                else
                {
                    MessageBox.Show("해당 계정이 존재하지 않습니다.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("고유번호는 숫자만 입력 가능합니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 오류: " + ex.Message);
            }
        }



        private void BtnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signup signupForm = new Signup();
            signupForm.FormClosed += (s, args) => this.Show();
            signupForm.Show();
        }
    }
}

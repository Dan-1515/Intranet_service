using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Intranet
{
    public partial class ReportControl : UserControl
    {
        private DB db;
        private Panel mainPanel;
        private Panel rightPanel;

        private Button submit;
        private Button btnClear;
        private Button btnEndRide;
        private Button btnStartRide;

        private TextBox txtPerson;
        private TextBox txtFine;
        private TextBox txtDetention;
        private TextBox txtBailFine;
        private TextBox txtBailDetention;

        private ListBox lbUser;
        private ListBox lbUsers;

        private string selectedRp = "";
        private List<string> selectedCrimes = new List<string>();
        public List<string> RidingUsers { get; }

        private Button[] robberyButtons;
        private Button[] storyButtons;

        private Panel panelLeft;
        private Panel panelRight;

        private ComboBox cbLevel;
        private ComboBox cbRP;

        private User loggedInUser;
        private List<User> workingUsers;

        private Main mainForm;
        private MypageControl mypageControl; // 추가

        public ReportControl(User user, DB dbInstance, List<User> workingUsers, Main main, MypageControl mypage = null)
        {
            InitializeComponent();
            InitializeRpUi();
            db = dbInstance;

            loggedInUser = user;
            this.workingUsers = workingUsers;
            mainForm = main;
            this.RidingUsers = main.RidingUsers;
            mypageControl = mypage; // MypageControl 전달

            // 이벤트 구독 (+= 사용)
            if (mainForm.Mypage != null)
            {
                mainForm.Mypage.OnWorkStatusChanged += (u) => RefreshWorkingUsers();
            }

            RefreshWorkingUsers();
        }

        private void InitializeRpUi()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(30, 30, 30);

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                BackColor = Color.FromArgb(30, 30, 30),
            };
            this.Controls.Add(mainPanel);

            // 강도RP 버튼
            Label lblRobbery = new Label
            {
                Text = "강도RP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(10, 60),
                AutoSize = true
            };
            mainPanel.Controls.Add(lblRobbery);

            FlowLayoutPanel flpRobbery = new FlowLayoutPanel
            {
                Location = new Point(10, 85),
                Size = new Size(650, 65),
                AutoSize = false,
                BackColor = Color.Transparent
            };
            var robberyData = new Dictionary<string, List<string>>
            {
                { "ATM", new List<string> { "ATM"} },
                { "편의점", new List<string> { "편의점" } },
                { "북부빈집", new List<string> { "북부빈집" } },
                { "닭공장", new List<string> { "닭공장" } },
                { "북부은행", new List<string> { "북부은행" } }
            };
            string[] robberyNames = robberyData.Keys.ToArray();
            robberyButtons = robberyNames.Select(name => CreateSelectableButton(name, robberyData[name])).ToArray();
            foreach (var btn in robberyButtons) flpRobbery.Controls.Add(btn);
            mainPanel.Controls.Add(flpRobbery);

            // 스토리RP 버튼
            Label lblStory = new Label
            {
                Text = "스토리RP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(10, 155),
                AutoSize = true
            };
            mainPanel.Controls.Add(lblStory);

            FlowLayoutPanel flpStory = new FlowLayoutPanel
            {
                Location = new Point(10, 190),
                Size = new Size(650, 65),
                AutoSize = false,
                BackColor = Color.Transparent
            };
            var storyData = new Dictionary<string, List<string>>
            {
                { "수배", new List<string> { "수배" } },
                { "즉흥", new List<string> { "즉흥" } },
                { "영장", new List<string> { "영장" } }
            };
            string[] storyNames = storyData.Keys.ToArray();
            storyButtons = storyNames.Select(name => CreateSelectableButton(name, storyData[name])).ToArray();
            foreach (var btn in storyButtons) flpStory.Controls.Add(btn);
            mainPanel.Controls.Add(flpStory);

            // 토마호크 운행표 & 보고서
            int panelsTop = flpStory.Bottom + 20;
            int panelsHeight = 300;
            int panelsWidth = (flpStory.Width - 25) / 2;

            panelLeft = new Panel
            {
                Location = new Point(flpRobbery.Left, panelsTop),
                Size = new Size(panelsWidth, panelsHeight),
                BackColor = Color.FromArgb(30, 30, 30)
            };
            mainPanel.Controls.Add(panelLeft);

            Label lblPanelLeftTitle = new Label
            {
                Text = "🚔 토마호크 운행표",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(70, 10),
                AutoSize = true
            };
            panelLeft.Controls.Add(lblPanelLeftTitle);

            lbUser = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(panelLeft.Width - 20, 200),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.MultiExtended
            };
            panelLeft.Controls.Add(lbUser);

            panelRight = new Panel
            {
                Location = new Point(panelLeft.Right + 10, panelsTop),
                Size = new Size(panelsWidth, panelsHeight),
                BackColor = Color.FromArgb(30, 30, 30)
            };
            mainPanel.Controls.Add(panelRight);

            Label lblPanelRightTitle = new Label
            {
                Text = "🚔 토마호크 운행 보고서",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(50, 10),
                AutoSize = true
            };
            panelRight.Controls.Add(lblPanelRightTitle);

            Label lblLevel = new Label
            {
                Text = "탑승자 직급 선택",
                Location = new Point(90, 50),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            panelRight.Controls.Add(lblLevel);

            cbLevel = new ComboBox
            {
                Location = new Point(50, 80),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            cbLevel.Items.AddRange(new string[] { "고위/간부직", "일반직", "특임대", "타격대", "항공팀" });
            panelRight.Controls.Add(cbLevel);

            Label lblRP = new Label
            {
                Text = "탑승자 참여 RP 선택",
                Location = new Point(80, 120),
                Size = new Size(200, 20),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            panelRight.Controls.Add(lblRP);

            cbRP = new ComboBox
            {
                Location = new Point(50, 150),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            cbRP.Items.AddRange(new string[] { "출석/수배", "즉흥", "순찰" });
            panelRight.Controls.Add(cbRP);

            btnStartRide = new Button
            {
                Text = "탑승 시작",
                Size = new Size(80, 30),
                Location = new Point(110, 200),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStartRide.FlatAppearance.BorderSize = 0;
            btnStartRide.Click += BtnStartRide_Click;
            panelRight.Controls.Add(btnStartRide);

            btnEndRide = new Button
            {
                Text = "탑승 종료",
                Size = new Size(80, 30),
                Location = new Point(110, 200),
                BackColor = Color.FromArgb(150, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnEndRide.Click += BtnEndRide_Click;
            panelRight.Controls.Add(btnEndRide);

            rightPanel = new Panel
            {
                Location = new Point(mainPanel.Width - 250, 10),
                BackColor = Color.FromArgb(30, 30, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Size = new Size(300, 600),
            };
            this.Controls.Add(rightPanel);
            rightPanel.BringToFront();

            submit = new Button
            {
                Text = "보고서 작성",
                Size = new Size(95, 30),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(rightPanel.Width - 110, 10)
            };
            submit.FlatAppearance.BorderSize = 0;
            submit.MouseEnter += (s, e) => submit.BackColor = Color.FromArgb(100, 100, 100);
            submit.MouseLeave += (s, e) => submit.BackColor = Color.FromArgb(70, 70, 70);
            submit.Click += btnSubmit_Click;
            rightPanel.Controls.Add(submit);

            Label lblSelectedTitle = new Label
            {
                Text = "참여자 선택",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(5, 14),
                AutoSize = true
            };
            rightPanel.Controls.Add(lblSelectedTitle);

            lbUsers = new ListBox
            {
                Location = new Point(10, submit.Bottom + 10),
                Size = new Size(rightPanel.Width - 20, 200),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.MultiExtended,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 24,
            };
            lbUsers.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                e.DrawBackground();
                string text = lbUsers.Items[e.Index].ToString();
                using (Brush brush = new SolidBrush(e.ForeColor))
                    e.Graphics.DrawString(text, e.Font, brush, e.Bounds);
                e.DrawFocusRectangle();
            };
            rightPanel.Controls.Add(lbUsers);

            if (loggedInUser != null)
                lbUsers.Items.Add($"{loggedInUser.UserId} | {loggedInUser.Name}");

            CreateFineDetentionControls();

            btnClear = new Button
            {
                Text = "초기화",
                Size = new Size(280, 30),
                Location = new Point(10, 555),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnClear.Click += (s, e) =>
            {
                selectedRp = "";
                selectedCrimes.Clear();
                foreach (var b in robberyButtons) b.BackColor = Color.FromArgb(60, 60, 60);
                foreach (var b in storyButtons) b.BackColor = Color.FromArgb(60, 60, 60);
                lbUsers.ClearSelected();
                txtFine.Clear();
                txtDetention.Clear();
                txtBailFine.Clear();
                txtBailDetention.Clear();
                txtPerson.Clear();
            };
            rightPanel.Controls.Add(btnClear);

            UpdateRightPanelLocation();
            this.Resize += (s, e) => UpdateRightPanelLocation();
        }

        private void BtnStartRide_Click(object sender, EventArgs e)
        {
            if (cbLevel.SelectedItem == null || cbRP.SelectedItem == null)
            {
                MessageBox.Show("직급과 RP를 모두 선택해주세요.");
                return;
            }

            string level = cbLevel.SelectedItem.ToString();
            string rp = cbRP.SelectedItem.ToString();
            string userDisplay = $"{loggedInUser.UserId} | {loggedInUser.Name} | {level} | {rp}";

            if (!mainForm.RidingUsers.Contains(userDisplay))
                mainForm.RidingUsers.Add(userDisplay);

            RefreshLbUser();

            btnStartRide.Visible = false;
            btnEndRide.Visible = true;
        }

        private void BtnEndRide_Click(object sender, EventArgs e)
        {
            string userDisplay = mainForm.RidingUsers.FirstOrDefault(x => x.StartsWith($"{loggedInUser.UserId} |"));
            if (userDisplay != null)
                mainForm.RidingUsers.Remove(userDisplay);

            RefreshLbUser();

            btnEndRide.Visible = false;
            btnStartRide.Visible = true;
        }

        public void RefreshLbUser()
        {
            lbUser.Items.Clear();
            foreach (var user in mainForm.RidingUsers)
                lbUser.Items.Add(user);
        }

        private void CreateFineDetentionControls()
        {
            Label lblCheck = new Label
            {
                Text = "벌금/구금 확인",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(5, 255),
                AutoSize = true
            };
            rightPanel.Controls.Add(lblCheck);

            Label lblPerson = new Label
            {
                Text = "상대측 참여 인원 수",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.White,
                Location = new Point(5, 285),
                AutoSize = true
            };
            rightPanel.Controls.Add(lblPerson);

            txtPerson = new TextBox
            {
                Location = new Point(10, 305),
                Size = new Size(280, 25),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White
            };
            txtPerson.KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            txtPerson.TextChanged += (s, e) => UpdateFineAndDetention();
            rightPanel.Controls.Add(txtPerson);

            txtFine = CreateReadonlyTextBox(10, 355);
            rightPanel.Controls.Add(CreateLabel("벌금", 5, 335));
            rightPanel.Controls.Add(txtFine);

            txtDetention = CreateReadonlyTextBox(10, 405);
            rightPanel.Controls.Add(CreateLabel("구금", 5, 385));
            rightPanel.Controls.Add(txtDetention);

            txtBailFine = CreateReadonlyTextBox(10, 455);
            rightPanel.Controls.Add(CreateLabel("벌금 (보석금 포함)", 5, 435));
            rightPanel.Controls.Add(txtBailFine);

            txtBailDetention = CreateReadonlyTextBox(10, 505);
            rightPanel.Controls.Add(CreateLabel("구금 (보석금 포함)", 5, 485));
            rightPanel.Controls.Add(txtBailDetention);
        }

        private TextBox CreateReadonlyTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(280, 25),
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White
            };
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.White,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private Button CreateSelectableButton(string text, List<string> relatedCrimes)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Margin = new Padding(4),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btn.FlatAppearance.BorderSize = 1;

            btn.Click += (s, e) =>
            {
                foreach (var b in robberyButtons) b.BackColor = Color.FromArgb(60, 60, 60);
                foreach (var b in storyButtons) b.BackColor = Color.FromArgb(60, 60, 60);

                btn.BackColor = Color.FromArgb(100, 140, 240);
                selectedRp = btn.Text;
                selectedCrimes = new List<string>(relatedCrimes);
                UpdateFineAndDetention();
            };

            return btn;
        }

        private void UpdateRightPanelLocation()
        {
            if (rightPanel == null || mainPanel == null) return;
            int x = this.Width - rightPanel.Width - 30;
            int y = (this.Height - rightPanel.Height) / 2;
            rightPanel.Location = new Point(x, y);
            mainPanel.Width = this.Width - rightPanel.Width - 40;
        }

        private void UpdateFineAndDetention()
        {
            long totalFine = 0;
            int totalDetention = 0;
            long totalBailFine = 0;
            int totalBailDetention = 10;

            int participantCount = 1;
            if (!int.TryParse(txtPerson.Text.Trim(), out participantCount) || participantCount < 1)
                participantCount = 1;

            Dictionary<string, long> extraBailFinePerPerson = new Dictionary<string, long>
            {
                { "ATM", 100_000_000 },
                { "편의점", 50_000_000 },
                { "북부빈집", 50_000_000 },
                { "닭공장", 200_000_000 },
                { "북부은행", 200_000_000 }
            };

            Dictionary<string, long> extraFinePerPerson = new Dictionary<string, long>
            {
                { "수배", 150_000_000 },
                { "즉흥", 100_000_000 },
                { "영장", 100_000_000 }
            };

            foreach (var crime in selectedCrimes)
            {
                switch (crime)
                {
                    case "ATM": totalFine += 400_000_000; totalDetention += 10; totalBailFine += 500_000_000; break;
                    case "편의점": totalFine += 200_000_000; totalDetention += 10; totalBailFine += 300_000_000; break;
                    case "북부빈집": totalFine += 100_000_000; totalDetention += 10; totalBailFine += 200_000_000; break;
                    case "닭공장": totalFine += 1_200_000_000; totalDetention += 30; totalBailFine += 1_400_000_000; break;
                    case "북부은행": totalFine += 1_200_000_000; totalDetention += 30; totalBailFine += 1_400_000_000; break;
                    case "수배": totalFine += 400_000_000; totalDetention += 25; totalBailFine += 550_000_000; break;
                    case "즉흥": totalFine += 300_000_000; totalDetention += 20; totalBailFine += 400_000_000; break;
                    case "영장": totalFine += 500_000_000; totalDetention += 20; totalBailFine += 600_000_000; break;
                }
            }

            if (participantCount > 1)
            {
                int extraPeople = participantCount - 1;
                foreach (var crime in selectedCrimes)
                {
                    if (extraBailFinePerPerson.TryGetValue(crime, out long extraBail))
                        totalBailFine += extraBail * extraPeople;
                }
                foreach (var crime in selectedCrimes)
                {
                    if (extraFinePerPerson.TryGetValue(crime, out long extra))
                    {
                        totalFine += extra * extraPeople;
                        totalBailFine += extra * extraPeople;
                    }
                }
            }

            txtFine.Text = $"{totalFine:N0}원";
            txtDetention.Text = $"{totalDetention}분";
            txtBailFine.Text = $"{totalBailFine:N0}원";
            txtBailDetention.Text = $"{totalBailDetention}분";
        }

        public void RefreshWorkingUsers()
        {
            lbUsers.Items.Clear();
            var workingUsersFromDb = db.GetIsUserCheckedIn();
            foreach (var user in workingUsersFromDb)
            {
                lbUsers.Items.Add($"{user.UserId} | {user.Name}");
            }
        }
        public event Action OnRpUpdated;

        private readonly DiscordWebhook webhook = new DiscordWebhook("https://discord.com/api/webhooks/1406750222960300173/_FH9fZisjmjYCaCGtZr49RxtqV5vKfm5FrBckE2NVoPpeyowP0jiBJUEJNnG3fItqjD4");

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (lbUsers.SelectedItems.Count == 0)
                {
                    MessageBox.Show("참여자를 선택해주세요.");
                    return;
                }

                var selectedUserIds = new List<int>();
                var selectedUserNames = new List<string>();

                foreach (var item in lbUsers.SelectedItems)
                {
                    var parts = item.ToString().Split('|');
                    if (parts.Length >= 2)
                    {
                        if (int.TryParse(parts[0].Trim(), out int id))
                        {
                            selectedUserIds.Add(id);
                            selectedUserNames.Add(parts[1].Trim());
                        }
                    }
                }

                if (!db.AddRpForUsers(selectedUserIds))
                {
                    MessageBox.Show("RP 업데이트 중 오류 발생.");
                    return;
                }

                RefreshWorkingUsers(); // UI 갱신
                OnRpUpdated?.Invoke();  // 외부에 이벤트 전달

                // === 안전하게 MypageControl UI 갱신 ===
                if (mypageControl != null)
                {
                    foreach (int userId in selectedUserIds)
                    {
                        mypageControl.IncrementRpForUser(userId);
                    }
                }

                string rp = string.IsNullOrEmpty(selectedRp) ? "" : selectedRp;
                int participantCount = int.TryParse(txtPerson.Text, out int pc) && pc > 0 ? pc : 1;

                string description =
                    $"**참여 RP : ** {rp}\n\n" +
                    $"**상대측 참여 인원 수 : ** {participantCount}명 \n\n" +
                    $"**참여 보안관 : ** {string.Join(", ", selectedUserNames)}";

                await webhook.SendEmbedAsync(
                    title: "🕋 RP 보고서 \n\n",
                    description: description,
                    colorHex: 0x1E1E1E,
                    footerText: $"전송 시각 : {DateTime.Now:yyyy-MM-dd HH:mm:ss} • ⓒ 2025 dadev"
                );

                MessageBox.Show("보고서 작성 완료");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"로그 전송 중 오류 발생:\n{ex.Message}");
            }
        }

    }
}

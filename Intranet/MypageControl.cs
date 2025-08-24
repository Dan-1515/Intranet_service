using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Intranet
{
    public partial class MypageControl : UserControl
    {
        private Panel profilePanel;
        private Label lblNickname;
        private Label lblRank;
        private Label lblUserId;
        private PictureBox pbAvatar;

        private Button btnToggleWork;

        private Label lblDate;
        private Label lblTime;
        private System.Windows.Forms.Timer timerDateTime;

        private Panel noticePanel;
        private Label[] lblNotices;

        private Label lblWorkTimeTitle;
        private ListBox lbWorkTimeRank;
        private Label lblMyWorkTime;

        private Label lblRpTitle;
        private ListBox lbRpRank;
        private Label lblTotalRp;

        private bool isCheckedIn = false;

        private DB db;
        private User currentUser;

        public event Action<User> OnWorkStatusChanged;

        public MypageControl(DB dbInstance, User loggedInUser)
        {
            db = dbInstance;
            currentUser = loggedInUser;

            InitializeComponent();
            InitCustomControls();

            this.Resize += MypageControl_Resize;
            this.VisibleChanged += MypageControl_VisibleChanged;
        }

        private void InitCustomControls()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Dock = DockStyle.Fill;

            // 출근 버튼
            btnToggleWork = CreateButton("출근", 20, 20);
            btnToggleWork.Click += BtnToggleWork_Click;
            btnToggleWork.BackColor = isCheckedIn ? Color.Green : Color.Gray;
            this.Controls.Add(btnToggleWork);

            // 날짜/시간
            lblDate = CreateLabel(DateTime.Now.ToString("yyyy-MM-dd"), 0, 20, 10, FontStyle.Bold);
            this.Controls.Add(lblDate);
            lblTime = CreateLabel(DateTime.Now.ToString("HH:mm"), 0, 0, 10, FontStyle.Regular, Color.LightGray);
            this.Controls.Add(lblTime);

            timerDateTime = new System.Windows.Forms.Timer { Interval = 1000 };
            timerDateTime.Tick += TimerDateTime_Tick;
            timerDateTime.Start();

            // 프로필 패널
            profilePanel = new Panel
            {
                Size = new Size(220, 140),
                BackColor = Color.FromArgb(50, 50, 50)
            };
            this.Controls.Add(profilePanel);

            pbAvatar = new PictureBox
            {
                Size = new Size(80, 80),
                Location = new Point(10, 10),
                BackColor = Color.Gray,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            profilePanel.Controls.Add(pbAvatar);

            lblNickname = CreateLabel("닉네임", 100, 15, 10, FontStyle.Bold);
            profilePanel.Controls.Add(lblNickname);
            lblRank = CreateLabel("직급", 100, 45, 9, FontStyle.Regular, Color.LightGray);
            profilePanel.Controls.Add(lblRank);
            lblUserId = CreateLabel("ID: 0001", 100, 70, 9, FontStyle.Regular, Color.LightGray);
            profilePanel.Controls.Add(lblUserId);

            // 공지 패널
            noticePanel = new Panel
            {
                Size = new Size(500, 140),
                BackColor = Color.FromArgb(50, 50, 50)
            };
            this.Controls.Add(noticePanel);

            lblNotices = new Label[3];
            string[] existingNotices = db.GetFixedNotices();

            int labelHeight = 40;
            int verticalSpacing = 5;

            for (int i = 0; i < lblNotices.Length; i++)
            {
                lblNotices[i] = new Label
                {
                    Text = i < existingNotices.Length ? existingNotices[i] : "",
                    Size = new Size(480, labelHeight),
                    Location = new Point(10, i * (labelHeight + verticalSpacing) + 10),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    AutoEllipsis = true
                };
                noticePanel.Controls.Add(lblNotices[i]);
            }

            // 출근시간 랭킹
            lblWorkTimeTitle = CreateLabel("출근시간 순위", 0, 0, 10, FontStyle.Bold);
            this.Controls.Add(lblWorkTimeTitle);
            lbWorkTimeRank = CreateListBox(0, 0);
            lbWorkTimeRank.Size = new Size(240, 150);
            this.Controls.Add(lbWorkTimeRank);
            lblMyWorkTime = CreateLabel("내 출근시간: 0시간", 0, 0, 10, FontStyle.Bold);
            this.Controls.Add(lblMyWorkTime);

            // RP 랭킹
            lblRpTitle = CreateLabel("RP 순위", 0, 0, 10, FontStyle.Bold);
            this.Controls.Add(lblRpTitle);
            lbRpRank = CreateListBox(0, 0);
            lbRpRank.Size = new Size(240, 150);
            this.Controls.Add(lbRpRank);
            lblTotalRp = CreateLabel("RP 참여 횟수: 총 0회", 0, 0, 10, FontStyle.Bold);
            this.Controls.Add(lblTotalRp);

            CenterAllControls();
            LoadProfileFromDb(); // 한 번만 로드
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(110, 40),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Gray;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(100, 100, 100);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(70, 70, 70);
            return btn;
        }

        private Label CreateLabel(string text, int x, int y, float fontSize, FontStyle style, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = color ?? Color.White,
                Font = new Font("Segoe UI", fontSize, style)
            };
        }

        private ListBox CreateListBox(int x, int y)
        {
            return new ListBox
            {
                Location = new Point(x, y),
                Size = new Size(180, 120),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void TimerDateTime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd(ddd)");
            lblDate.Left = this.Width / 2 - lblDate.Width / 2;
            lblTime.Left = this.Width / 2 - lblTime.Width / 2;
        }

        private void MypageControl_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                timerDateTime.Start();
                RefreshData();
            }
            else
            {
                timerDateTime.Stop();
            }
        }

        private DateTime? workStartTime = null;

        private readonly DiscordWebhook workWebhook = new DiscordWebhook("https://discord.com/api/webhooks/1407858160181706814/tNeznXlnL2dwjS3zrVl7FhjIU22DSnPlS4nmpyV19SR2SycbBTsBBprduRhyP_oh1ewu");

        private async void BtnToggleWork_Click(object sender, EventArgs e)
        {
            try
            {
                isCheckedIn = !isCheckedIn;
                btnToggleWork.Text = isCheckedIn ? "퇴근" : "출근";

                DateTime now = DateTime.Now;

                if (isCheckedIn)
                {
                    workStartTime = now;
                    currentUser.CheckInTime = now;
                    db.SetCheckIn(currentUser.UserId, workStartTime.Value);
                    currentUser.IsWorking = true;

                    if (workWebhook != null)
                        await workWebhook.SendWorkLogAsync(
                            currentUser.Name,
                            isCheckedIn,
                            currentUser,
                            workStartTime.Value,
                            null
                        );
                }
                else
                {
                    if (workStartTime == null) workStartTime = now;
                    currentUser.CheckOutTime = now;
                    db.SetCheckOut(currentUser.UserId, now);
                    currentUser.IsWorking = false;

                    if (workWebhook != null)
                        await workWebhook.SendWorkLogAsync(
                            currentUser.Name,
                            isCheckedIn,
                            currentUser,
                            currentUser.CheckInTime.Value,
                            currentUser.CheckOutTime
                        );
                }

                RefreshData();
                UpdateMyWorkTime();
                UpdateWorkTimeRanking();

                OnWorkStatusChanged?.Invoke(currentUser); // 이벤트 호출
            }
            catch (Exception ex)
            {
                MessageBox.Show($"출퇴근 처리 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RefreshData()
        {
            InitializeCheckInStatus();
            LoadRpRank();
            string[] notices = db.GetFixedNotices();
            UpdateNotices(notices);
        }

        private void UpdateMyWorkTime()
        {
            TimeSpan workTimeSpan = db.GetUserWorkTimeSpan(currentUser.UserId);
            lblMyWorkTime.Text = $"내 출근시간: {(int)workTimeSpan.TotalHours}시간 {workTimeSpan.Minutes}분";
        }

        private void UpdateWorkTimeRanking()
        {
            var rankedUsers = db.GetWorkTimeRank(5);
            UpdateWorkTimeRank(rankedUsers);
        }

        public void InitializeCheckInStatus()
        {
            try
            {
                isCheckedIn = db.IsUserCheckedIn(currentUser.UserId);
                btnToggleWork.Text = isCheckedIn ? "퇴근" : "출근";

                if (isCheckedIn)
                    workStartTime = db.GetCheckInTime(currentUser.UserId);
                else
                    workStartTime = null;

                UpdateMyWorkTime();
                UpdateWorkTimeRanking();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"초기화 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UpdateTotalRp()
        {
            lblTotalRp.Text = $"RP 참여 횟수: 총 {db.GetTotalRp(currentUser.UserId)}회";
        }

        public void UpdateWorkTimeRank(List<User> rankedUsers)
        {
            if (rankedUsers == null)
                rankedUsers = new List<User>();

            lbWorkTimeRank.Items.Clear();

            for (int i = 0; i < 5; i++)
            {
                string text;
                if (i < rankedUsers.Count)
                {
                    TimeSpan ts = db.GetUserWorkTimeSpan(rankedUsers[i].UserId);
                    text = $"{i + 1}위  {rankedUsers[i].Name} ({(int)ts.TotalHours}시간 {ts.Minutes}분)";
                }
                else text = $"{i + 1}위  -";

                lbWorkTimeRank.Items.Add(text);
            }

            var myTime = db.GetUserWorkTimeSpan(currentUser.UserId);
            int myIndex = rankedUsers.FindIndex(u => u.UserId == currentUser.UserId);
            if (myIndex == -1 || myIndex >= 5)
                lbWorkTimeRank.Items.Add($"-   {currentUser.Name} ({(int)myTime.TotalHours}시간 {myTime.Minutes}분)");
        }

        private void MypageControl_Resize(object sender, EventArgs e)
        {
            CenterAllControls();
        }

        private void CenterAllControls()
        {
            int centerX = this.Width / 2;

            btnToggleWork.Left = 20;
            btnToggleWork.Top = 20;

            lblDate.Left = centerX - lblDate.Width / 2;
            lblDate.Top = 20;
            lblTime.Left = centerX - lblTime.Width / 2;
            lblTime.Top = lblDate.Bottom + 5;

            int panelsWidth = profilePanel.Width + 20 + noticePanel.Width;
            int startX = centerX - panelsWidth / 2;
            profilePanel.Left = startX;
            profilePanel.Top = btnToggleWork.Bottom + 20;
            noticePanel.Left = profilePanel.Right + 20;
            noticePanel.Top = profilePanel.Top;

            int rankWidth = lbWorkTimeRank.Width + 50 + lbRpRank.Width;
            int rankStartX = centerX - rankWidth / 2;
            lblWorkTimeTitle.Left = rankStartX;
            lblWorkTimeTitle.Top = profilePanel.Bottom + 20;
            lbWorkTimeRank.Left = rankStartX;
            lbWorkTimeRank.Top = lblWorkTimeTitle.Bottom + 5;
            lblMyWorkTime.Left = lbWorkTimeRank.Left;
            lblMyWorkTime.Top = lbWorkTimeRank.Bottom + 5;

            lblRpTitle.Left = lbWorkTimeRank.Right + 50;
            lblRpTitle.Top = lblWorkTimeTitle.Top;
            lbRpRank.Left = lblRpTitle.Left;
            lbRpRank.Top = lblRpTitle.Bottom + 5;
            lblTotalRp.Left = lbRpRank.Left;
            lblTotalRp.Top = lbRpRank.Bottom + 5;
        }

        private void LoadProfileFromDb()
        {
            var profile = db.GetUserProfile(currentUser.UserId);
            if (profile != null)
                UpdateProfile(profile.Name, profile.Role, profile.UserId.ToString(), profile.Avatar);

            LoadWorkTimeRank();
            LoadRpRank();

            string[] notices = db.GetFixedNotices();
            UpdateNotices(notices);
        }

        private void LoadWorkTimeRank()
        {
            lbWorkTimeRank.Items.Clear();
            var allUsers = db.GetIsUserCheckedIn();
            var workTimeList = allUsers.Select(u =>
            {
                var ts = db.GetUserWorkTimeSpan(u.UserId);
                return (u.UserId, u.Name, ts);
            })
            .OrderByDescending(x => x.ts)
            .ToList();

            for (int i = 0; i < 5; i++)
            {
                if (i < workTimeList.Count)
                {
                    var ts = workTimeList[i].ts;
                    lbWorkTimeRank.Items.Add($"{i + 1}위  {workTimeList[i].Name} ({(int)ts.TotalHours}시간 {ts.Minutes}분)");
                }
                else lbWorkTimeRank.Items.Add($"{i + 1}위  -");
            }

            int myIndex = workTimeList.FindIndex(x => x.UserId == currentUser.UserId);
            if (myIndex >= 5 && myIndex >= 0)
            {
                var myTime = workTimeList[myIndex].ts;
                lbWorkTimeRank.Items.Add($"-   {currentUser.Name} ({(int)myTime.TotalHours}시간 {myTime.Minutes}분)");
            }

            if (myIndex >= 0)
            {
                var myWorkTime = workTimeList[myIndex].ts;
                lblMyWorkTime.Text = $"내 출근시간: {(int)myWorkTime.TotalHours}시간 {myWorkTime.Minutes}분";
            }
            else lblMyWorkTime.Text = "내 출근시간: -";
        }

        private void LoadRpRank()
        {
            var rpRank = db.GetRpRank(5);
            lbRpRank.Items.Clear();
            for (int i = 0; i < 5; i++)
            {
                if (i < rpRank.Count)
                    lbRpRank.Items.Add($"{i + 1}위  {rpRank[i].Name} ({db.GetTotalRp(rpRank[i].UserId)}회)");
                else
                    lbRpRank.Items.Add($"{i + 1}위  -");
            }

            bool isInTop5 = rpRank.Any(u => u.UserId == currentUser.UserId);
            if (!isInTop5)
                lbRpRank.Items.Add($"-   {currentUser.Name} ({db.GetTotalRp(currentUser.UserId)}회)");

            lblTotalRp.Text = $"RP 참여 횟수: 총 {db.GetTotalRp(currentUser.UserId)}회";
        }

        public void UpdateNotices(string[] notices)
        {
            for (int i = 0; i < lblNotices.Length; i++)
            {
                lblNotices[i].Text = i < notices.Length ? notices[i] : "";
            }
        }

        public void UpdateProfile(string nickname, string rank, string userIdText, Image avatar)
        {
            lblNickname.Text = nickname;
            lblRank.Text = rank;
            lblUserId.Text = $"ID: {userIdText}";
            if (avatar != null)
                pbAvatar.Image = avatar;
        }

        // --- 새로 추가: Report에서 RP 1회 증가 및 즉시 갱신 ---
        public void IncrementRpForUser(int userId)
        {
            db.IncrementRp(userId); // DB에 RP +1 적용
            if (currentUser.UserId == userId)
            {
                lblTotalRp.Text = $"RP 참여 횟수: 총 {db.GetTotalRp(currentUser.UserId)}회";
            }
            LoadRpRank(); // 랭킹 갱신
        }

        public void RefreshRp()
        {
            lblTotalRp.Text = $"RP 참여 횟수: 총 {db.GetTotalRp(currentUser.UserId)}회";
            LoadRpRank();
        }
    }
}

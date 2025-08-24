using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Intranet
{
    public partial class Main : Form
    {
        private UserControl currentControl;
        private List<User> workingUsers = new List<User>();
        public List<string> RidingUsers { get; private set; } = new List<string>();

        private DB db;
        private User currentUser; // User 객체 전체 보관

        private ReportControl reportControl;
        public MypageControl Mypage { get; private set; }

        // 로그인 후 생성자
        public Main(User loggedInUser)
        {
            InitializeComponent();

            currentUser = loggedInUser;

            string connStr = "Server=localhost;Database=sheriff;Uid=root;Pwd=1515;";
            db = new DB(connStr);

            this.ClientSize = new System.Drawing.Size(1450, 830);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            string iconPath = System.IO.Path.Combine(Application.StartupPath, "logo.ico");
            if (System.IO.File.Exists(iconPath))
            {
                this.Icon = new Icon(iconPath);
            }


            // MypageControl 생성 시 currentUser 전달
            LoadControl(new MypageControl(db, currentUser));
        }

        // 기본 생성자 (디자인용)
        public Main(int userId, string userName, bool isAdmin)
        {
            InitializeComponent();

            currentUser = new User
            {
                UserId = userId,
                Name = userName,
            };

            string connStr = "Server=localhost;Database=sheriff;Uid=root;Pwd=1515;";
            db = new DB(connStr);

            this.ClientSize = new System.Drawing.Size(1450, 830);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            LoadControl(new MypageControl(db, currentUser));
        }

        private void LoadControl(UserControl control)
        {
            // 기존 컨트롤 숨기기
            if (currentControl != null)
                currentControl.Visible = false;

            currentControl = control;

            // 컨트롤이 아직 Controls에 없다면 추가
            if (!mainPanel.Controls.Contains(control))
            {
                control.Dock = DockStyle.Fill;
                mainPanel.Controls.Add(control);
            }

            // 선택한 컨트롤만 표시
            control.Visible = true;
        }

        private MypageControl mypageControl;
        private void btnMypage_Click(object sender, EventArgs e)
        {
            if (mypageControl == null)
            {
                mypageControl = new MypageControl(db, currentUser);

                // 이벤트 구독: 출근/퇴근 상태 변경 시 workingUsers 갱신
                mypageControl.OnWorkStatusChanged += User_WorkStatusChanged;

                LoadControl(mypageControl);
            }
            else
            {
                LoadControl(mypageControl); // 이미 생성된 컨트롤 재사용
                mypageControl.InitializeCheckInStatus();
            }
        }

        private void User_WorkStatusChanged(User user)
        {
            if (user.IsWorking)
            {
                if (!workingUsers.Contains(user))
                    workingUsers.Add(user);
            }
            else
            {
                if (workingUsers.Contains(user))
                    workingUsers.Remove(user);
            }

            // ReportControl에 반영
            reportControl?.RefreshLbUser();
        }

        private void btnToggleWork_Click(object sender, EventArgs e)
        {
            currentUser.IsWorking = !currentUser.IsWorking; // 상태 토글

            // workingUsers 갱신
            if (currentUser.IsWorking)
            {
                if (!workingUsers.Contains(currentUser))
                    workingUsers.Add(currentUser);
            }
            else
            {
                if (workingUsers.Contains(currentUser))
                    workingUsers.Remove(currentUser);
            }

            // ReportControl UI 갱신
            reportControl?.RefreshWorkingUsers();
        }


        private void btnCalculator_Click(object sender, EventArgs e)
        {
            LoadControl(new CalculatorControl(db));
        }

        private void btnSideNotice_Click(object sender, EventArgs e)
        {
            LoadControl(new SideNoticeControl(db));
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (reportControl == null) // 한 번만 생성
                reportControl = new ReportControl(currentUser, db, this.workingUsers, this);

            LoadControl(reportControl);       // 기존 컨트롤 재사용
            reportControl.RefreshLbUser();    // 참여자 리스트 갱신

            // RP 작성 후 Mypage 갱신
            mypageControl?.RefreshRp();
        }
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            if (currentUser.IsAdmin)
            {
                // 기존 MypageControl 인스턴스를 만들어 연결
                MypageControl mypage = new MypageControl(db, currentUser);

                // AdminControl 생성 후 MypageControl 참조 연결
                AdminControl admin = new AdminControl(currentUser.UserId, true, db)
                {
                    MypageControlInstance = mypage
                };

                LoadControl(admin);
            }
            else
            {
                MessageBox.Show("권한이 없습니다.", "접근 거부", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("로그아웃 하시겠습니까?", "로그아웃",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();
                this.Close();
            }
        }
    }
}

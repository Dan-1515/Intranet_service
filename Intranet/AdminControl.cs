// AdminControl.cs
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Intranet
{
    public partial class AdminControl : UserControl
    {
        private DB db;
        private int userId;
        private bool isAdmin;

        private Panel panelNotice;
        private Panel panelSignupWaiting;
        private Panel panelResetTime;
        private Panel panelResetCounting;
        private Panel panelUserlist;
        private Panel panelExtra1;

        private ListBox lbUsers;
        private ListBox lbTimes;
        private ListBox lbCounting;
        private ListBox lbWaiting;
        private Button btnApprove;
        private Button btnUpdate;

        private TextBox txtUserId;
        private TextBox txtName;
        private TextBox txtRank;

        // 공지 관련 필드
        private ListBox lbNotices;
        private TextBox txtNotice;
        private Button btnRegister;

        // 마이페이지 컨트롤 참조
        public MypageControl MypageControlInstance { get; set; }

        public AdminControl(int userId, bool isAdmin, DB dbInstance)
        {
            this.userId = userId;
            this.isAdmin = isAdmin;
            this.db = dbInstance;

            InitializeUI();
            LoadWaitingUsers();
            LoadAllUsers();
            LoadCountingList();
            LoadTimesList();
            AttachResetButtons();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Dock = DockStyle.Fill;

            TableLayoutPanel table = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(10)
            };
            for (int i = 0; i < 3; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            for (int i = 0; i < 2; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            // ────────── 회원가입 대기 목록 패널 ──────────
            panelSignupWaiting = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };
            panelSignupWaiting.Controls.Add(new Label()
            {
                Text = "회원가입 대기 목록",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(120, 10),
                AutoSize = true
            });

            lbWaiting = new ListBox()
            {
                Location = new Point(80, 50),
                Size = new Size(250, 300),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            panelSignupWaiting.Controls.Add(lbWaiting);

            btnApprove = new Button()
            {
                Text = "가입 승인",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(160, 355)
            };
            btnApprove.Click += BtnApprove_Click;
            panelSignupWaiting.Controls.Add(btnApprove);

            // ────────── 전체 유저 목록 ──────────
            panelUserlist = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };
            panelUserlist.Controls.Add(new Label()
            {
                Text = "전체 유저 목록",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(135, 10),
                AutoSize = true
            });

            lbUsers = new ListBox()
            {
                Location = new Point(20, 50),
                Size = new Size(230, 300),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
            };
            lbUsers.SelectedIndexChanged += LbUsers_SelectedIndexChanged;
            panelUserlist.Controls.Add(lbUsers);

            // ────────── 수정 UI ──────────
            txtUserId = new TextBox() { Location = new Point(270, 50), Size = new Size(120, 25) };
            txtName = new TextBox() { Location = new Point(270, 90), Size = new Size(120, 25) };
            txtRank = new TextBox() { Location = new Point(270, 130), Size = new Size(120, 25) };
            btnUpdate = new Button()
            {
                Text = "저장",
                Location = new Point(270, 170),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdate.Click += BtnUpdate_Click;
            panelUserlist.Controls.Add(txtUserId);
            panelUserlist.Controls.Add(txtName);
            panelUserlist.Controls.Add(txtRank);
            panelUserlist.Controls.Add(btnUpdate);

            // ────────── 출근시간 초기화 ──────────
            panelResetTime = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };
            panelResetTime.Controls.Add(new Label()
            {
                Text = "출근시간 초기화",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(135, 10),
                AutoSize = true
            });
            lbTimes = new ListBox()
            {
                Location = new Point(80, 50),
                Size = new Size(250, 300),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            panelResetTime.Controls.Add(lbTimes);
            panelResetTime.Controls.Add(new Button()
            {
                Text = "초기화",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(160, 355)
            });

            // ────────── RP 횟수 초기화 ──────────
            panelResetCounting = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };
            panelResetCounting.Controls.Add(new Label()
            {
                Text = "알피 횟수 초기화",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(125, 10),
                AutoSize = true
            });
            lbCounting = new ListBox()
            {
                Location = new Point(80, 50),
                Size = new Size(250, 300),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            panelResetCounting.Controls.Add(lbCounting);
            panelResetCounting.Controls.Add(new Button()
            {
                Text = "초기화",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(160, 355)
            });

            // ────────── 공지 등록/수정 ──────────
            panelNotice = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };
            panelNotice.Controls.Add(new Label()
            {
                Text = "공지 등록/수정",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(130, 10),
                AutoSize = true
            });

            lbNotices = new ListBox()
            {
                Location = new Point(50, 60),
                Size = new Size(300, 80),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            panelNotice.Controls.Add(lbNotices);

            txtNotice = new TextBox()
            {
                Location = new Point(50, 150),
                Size = new Size(300, 150),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Multiline = true
            };
            panelNotice.Controls.Add(txtNotice);

            btnRegister = new Button()
            {
                Text = "저장",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(70, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(160, 310)
            };
            panelNotice.Controls.Add(btnRegister);

            void LoadNoticesToList()
            {
                lbNotices.Items.Clear();
                string[] notices = db.GetFixedNotices();
                for (int i = 0; i < notices.Length; i++)
                {
                    lbNotices.Items.Add(string.IsNullOrEmpty(notices[i]) ? $"공지 {i + 1}" : notices[i]);
                }
            }
            LoadNoticesToList();

            lbNotices.SelectedIndexChanged += (s, e) =>
            {
                if (lbNotices.SelectedIndex >= 0)
                {
                    string[] notices = db.GetFixedNotices();
                    txtNotice.Text = notices[lbNotices.SelectedIndex];
                }
            };

            btnRegister.Click += (s, e) =>
            {
                int index = lbNotices.SelectedIndex;
                string newMessage = txtNotice.Text.Trim();

                if (string.IsNullOrEmpty(newMessage))
                {
                    MessageBox.Show("공지 내용을 입력해주세요.");
                    return;
                }

                if (index >= 0)
                {
                    db.UpdateNotice(index + 1, newMessage);
                    MessageBox.Show("공지 수정 완료!");
                }
                else
                {
                    int emptySlot = db.GetEmptyNoticeSlot();
                    if (emptySlot == -1)
                    {
                        MessageBox.Show("최대 3개의 공지만 등록 가능합니다.");
                        return;
                    }
                    db.SetNotice(emptySlot.ToString(), newMessage);
                    MessageBox.Show("공지 등록 완료!");
                }

                LoadNoticesToList();
                MypageControlInstance?.UpdateNotices(db.GetFixedNotices());

                lbNotices.ClearSelected();
                txtNotice.Clear();
            };

            // ────────── 추가 패널 ──────────
            panelExtra1 = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            table.Controls.Add(panelSignupWaiting, 0, 0);
            table.Controls.Add(panelUserlist, 1, 0);
            table.Controls.Add(panelExtra1, 2, 0);
            table.Controls.Add(panelResetTime, 0, 1);
            table.Controls.Add(panelResetCounting, 1, 1);
            table.Controls.Add(panelNotice, 2, 1);

            this.Controls.Add(table);
        }

        private void LoadCountingList()
        {
            lbCounting.Items.Clear();
            try
            {
                var users = db.GetIsUserCheckedIn();
                foreach (var user in users)
                {
                    int rpCount = db.GetTotalRp(user.UserId);
                    lbCounting.Items.Add($"{user.UserId} | {user.Name} | {rpCount}회");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("RP 목록 불러오기 실패: " + ex.Message);
            }
        }

        private void LoadWaitingUsers()
        {
            lbWaiting.Items.Clear();
            try
            {
                var waitingUsers = db.GetWaitingUsers();
                foreach (var user in waitingUsers)
                {
                    lbWaiting.Items.Add($"{user.UserId} | {user.Name}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("불러오기 실패: " + ex.Message);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (lbWaiting.SelectedItem == null)
            {
                MessageBox.Show("승인할 유저를 선택하세요.");
                return;
            }

            string selected = lbWaiting.SelectedItem.ToString();
            int selectedUserId = int.Parse(selected.Split('|')[0].Trim());

            try
            {
                bool success = db.ApproveUser(selectedUserId);
                if (success)
                {
                    MessageBox.Show("승인이 완료되었습니다.");
                    LoadWaitingUsers();
                    LoadAllUsers();
                }
                else
                {
                    MessageBox.Show("승인 중 오류가 발생했습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("승인 처리 실패: " + ex.Message);
            }
        }

        private void LoadAllUsers()
        {
            lbUsers.Items.Clear();
            try
            {
                var users = db.GetIsUserCheckedIn();
                foreach (var user in users)
                {
                    lbUsers.Items.Add($"{user.UserId} | {user.Name} | {user.Role}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("유저 목록 불러오기 실패: " + ex.Message);
            }
        }

        private void LoadTimesList()
        {
            lbTimes.Items.Clear();
            try
            {
                var users = db.GetAllUsers();
                foreach (var user in users)
                {
                    TimeSpan totalTime = db.GetTotalWorkTime(user.UserId);
                    string formatted = FormatTimeSpan(totalTime);
                    lbTimes.Items.Add($"{user.UserId} | {user.Name} | {formatted}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("출근시간 목록 불러오기 실패: " + ex.Message);
            }
        }

        private string FormatTimeSpan(TimeSpan ts)
        {
            return $"{(int)ts.TotalDays}일 {ts.Hours}시간 {ts.Minutes}분 {ts.Seconds}초";
        }

        private void AttachResetButtons()
        {
            // RP 초기화
            Button btnResetCounting = panelResetCounting.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "초기화");
            if (btnResetCounting != null)
            {
                btnResetCounting.Click += (s, e) =>
                {
                    if (MessageBox.Show("모든 유저의 RP 횟수를 초기화하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        try
                        {
                            db.ResetAllRp();
                            LoadCountingList();
                            MessageBox.Show("RP 횟수가 초기화되었습니다.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("초기화 실패: " + ex.Message);
                        }
                    }
                };
            }

            // 출근시간 초기화
            Button btnResetTime = panelResetTime.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "초기화");
            if (btnResetTime != null)
            {
                btnResetTime.Click += (s, e) =>
                {
                    if (MessageBox.Show("모든 유저의 출근시간을 초기화하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        try
                        {
                            db.ResetAllWorkTime();
                            LoadTimesList();
                            MessageBox.Show("출근시간이 초기화되었습니다.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("초기화 실패: " + ex.Message);
                        }
                    }
                };
            }
        }

        private void LbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbUsers.SelectedItem == null) return;

            string[] parts = lbUsers.SelectedItem.ToString().Split('|');
            txtUserId.Text = parts[0].Trim();
            txtName.Text = parts[1].Trim();
            txtRank.Text = parts[2].Trim();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (lbUsers.SelectedItem == null)
            {
                MessageBox.Show("수정할 유저를 선택하세요.");
                return;
            }

            string[] parts = lbUsers.SelectedItem.ToString().Split('|');
            int oldId = int.Parse(parts[0].Trim());

            if (!int.TryParse(txtUserId.Text.Trim(), out int newId))
            {
                MessageBox.Show("고유번호는 숫자만 가능합니다.");
                return;
            }

            string name = txtName.Text.Trim();
            string rank = txtRank.Text.Trim();

            try
            {
                bool success = db.UpdateUser(oldId, newId, name, rank);
                if (success)
                {
                    MessageBox.Show("수정 완료");
                    LoadAllUsers();
                }
                else
                {
                    MessageBox.Show("수정 실패");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("수정 중 오류: " + ex.Message);
            }
        }
    }
}

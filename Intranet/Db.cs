using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Intranet
{
    public class DB
    {
        private readonly string connectionString;

        public DB(string connStr)
        {
            connectionString = connStr;
        }

        // ────────── 대기 유저 조회 ──────────
        public List<User> GetWaitingUsers()
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId, name FROM users WHERE approved = 0";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    UserId = reader.GetInt32("userId"),
                    Name = reader.GetString("name")
                });
            }
            return list;
        }

        // ────────── 유저 승인 ──────────
        public bool ApproveUser(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE users SET approved = 1 WHERE userId = @userId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ────────── 전체 유저 조회 ──────────
        public List<User> GetIsUserCheckedIn()
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId, name, Role, IsWorking, RP FROM users"; // RP 가져오기
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    UserId = reader.GetInt32("userId"),
                    Name = reader.GetString("name"),
                    Role = reader.GetString("Role"),
                    IsWorking = reader.GetBoolean("IsWorking"),
                    RP = reader.GetInt32("RP") // RP 컬럼
                });
            }
            return list;
        }

        // ────────── 전체 유저 조회 (AdminControl용) ──────────
        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId, name, Role, TotalWorkTime FROM users";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    UserId = reader.GetInt32("userId"),
                    Name = reader.GetString("name"),
                    Role = reader.GetString("Role"),
                    TotalWorkTime = TimeSpan.FromMinutes(reader.GetInt32("TotalWorkTime")) // 분 단위
                });
            }
            return list;
        }

        // ────────── 유저별 총 출근시간 가져오기 ──────────
        public TimeSpan GetTotalWorkTime(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT TotalWorkTime FROM users WHERE userId = @userId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            var result = cmd.ExecuteScalar();
            if (result != null && int.TryParse(result.ToString(), out int minutes))
            {
                return TimeSpan.FromMinutes(minutes);
            }
            return TimeSpan.Zero;
        }

        // ────────── 유저 정보 수정 ──────────
        public bool UpdateUser(int oldId, int newId, string name, string role)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("이름과 직급은 비워둘 수 없습니다.");
            if (newId <= 0)
                throw new ArgumentException("UserId는 0보다 큰 숫자여야 합니다.");

            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE users SET userId=@newId, name=@name, Role=@role WHERE userId=@oldId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@newId", newId);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@oldId", oldId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ────────── 공지 관련 ──────────
        public string[] GetFixedNotices()
        {
            string[] result = new string[3] { "", "", "" };
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT id, Message FROM notice WHERE id IN (1,2,3) ORDER BY id ASC";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string msg = reader.GetString("Message");
                if (id >= 1 && id <= 3)
                    result[id - 1] = msg;
            }
            return result;
        }

        public void SetNotice(string num, string message)
        {
            int id = int.Parse(num);
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            string insertQuery = "INSERT IGNORE INTO notice (id, Message, created_at) VALUES(@id, @msg, NOW())";
            using (var insertCmd = new MySqlCommand(insertQuery, conn))
            {
                insertCmd.Parameters.AddWithValue("@id", id);
                insertCmd.Parameters.AddWithValue("@msg", message);
                insertCmd.ExecuteNonQuery();
            }

            string updateQuery = "UPDATE notice SET Message=@msg, created_at=NOW() WHERE id=@id";
            using (var updateCmd = new MySqlCommand(updateQuery, conn))
            {
                updateCmd.Parameters.AddWithValue("@id", id);
                updateCmd.Parameters.AddWithValue("@msg", message);
                updateCmd.ExecuteNonQuery();
            }
        }

        public void UpdateNotice(int id, string message)
        {
            string query = "UPDATE notice SET Message=@msg, created_at=NOW() WHERE id=@id";
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@msg", message);
            cmd.ExecuteNonQuery();
        }

        public int GetEmptyNoticeSlot()
        {
            string query = "SELECT id FROM notice WHERE id IN (1,2,3) ORDER BY id ASC";
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            bool[] slots = new bool[3] { false, false, false };
            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                if (id >= 1 && id <= 3) slots[id - 1] = true;
            }
            for (int i = 0; i < 3; i++)
                if (!slots[i]) return i + 1;
            return -1;
        }

        // ────────── 출근/퇴근 기록 ──────────
        public void SetCheckOut(int userId, DateTime time)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            // 1. 이번 출근 시간 조회
            string selectQuery = "SELECT checkIn FROM worktime WHERE userId=@userId AND checkOut IS NULL";
            DateTime checkIn;
            using (var selectCmd = new MySqlCommand(selectQuery, conn))
            {
                selectCmd.Parameters.AddWithValue("@userId", userId);
                var result = selectCmd.ExecuteScalar();
                if (result == null) return; // 출근 기록 없으면 종료
                checkIn = Convert.ToDateTime(result);
            }

            // 2. 이번 근무 시간 계산 (분 단위)
            int minutesWorked = (int)(time - checkIn).TotalMinutes;

            // 3. worktime 업데이트
            string updateWorktime = "UPDATE worktime SET checkOut=@time WHERE userId=@userId AND checkOut IS NULL";
            using (var cmd = new MySqlCommand(updateWorktime, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.ExecuteNonQuery();
            }

            // 4. users.TotalWorkTime 누적
            string updateUser = "UPDATE users SET IsWorking=0, TotalWorkTime = IFNULL(TotalWorkTime,0) + @minutes WHERE userId=@userId";
            using (var cmd = new MySqlCommand(updateUser, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@minutes", minutesWorked);
                cmd.ExecuteNonQuery();
            }
        }

        // ────────── 출근 기록 ──────────
        public void SetCheckIn(int userId, DateTime time)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            // 1. worktime 테이블에 새로운 출근 기록 추가
            string insertWorktime = "INSERT INTO worktime (userId, checkIn) VALUES (@userId, @time)";
            using (var cmd = new MySqlCommand(insertWorktime, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.ExecuteNonQuery();
            }

            // 2. users 테이블 IsWorking 업데이트
            string updateUser = "UPDATE users SET IsWorking=1 WHERE userId=@userId";
            using (var cmd = new MySqlCommand(updateUser, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public TimeSpan GetUserWorkTimeSpan(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            string query = @"SELECT checkIn, checkOut 
                             FROM worktime 
                             WHERE userId=@userId";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);

            using var reader = cmd.ExecuteReader();
            int totalMinutes = 0;
            while (reader.Read())
            {
                DateTime checkIn = reader.GetDateTime("checkIn");
                DateTime checkOut = reader["checkOut"] != DBNull.Value ? reader.GetDateTime("checkOut") : DateTime.Now;
                totalMinutes += (int)(checkOut - checkIn).TotalMinutes;
            }

            return TimeSpan.FromMinutes(totalMinutes);
        }

        // ────────── RP 관련 ──────────
        public void IncrementRp(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE users SET RP = RP + 1 WHERE userId=@userId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.ExecuteNonQuery();
        }

        public int GetTotalRp(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT RP FROM users WHERE userId=@userId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            var result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        // ────────── RP 초기화 ──────────
        public void ResetAllRp()
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "UPDATE users SET RP = 0";
            using var cmd = new MySqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }

        // ────────── 출근시간 초기화 ──────────
        public void ResetAllWorkTime()
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query1 = "DELETE FROM worktime";
            using (var cmd1 = new MySqlCommand(query1, conn))
                cmd1.ExecuteNonQuery();

            string query2 = "UPDATE users SET IsWorking=0, TotalWorkTime=0";
            using (var cmd2 = new MySqlCommand(query2, conn))
                cmd2.ExecuteNonQuery();
        }

        // ────────── 기타 유저 조회 및 랭킹 ──────────
        public List<User> GetWorkTimeRank(int topN)
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = @"SELECT users.userId, users.name, 
                            SUM(TIMESTAMPDIFF(MINUTE, checkIn, IFNULL(checkOut,NOW()))) as minutes
                             FROM worktime 
                             INNER JOIN users ON worktime.userId = users.userId 
                             GROUP BY users.userId 
                             ORDER BY minutes DESC 
                             LIMIT @topN";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@topN", topN);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    UserId = reader.GetInt32("userId"),
                    Name = reader.GetString("name"),
                    TotalWorkTime = TimeSpan.FromMinutes(reader.GetInt32("minutes"))
                });
            }
            return list;
        }

        public List<(int UserId, string Name, int Rp)> GetRpRank(int topN)
        {
            var list = new List<(int, string, int)>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId, name, RP FROM users ORDER BY RP DESC LIMIT @topN";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@topN", topN);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((reader.GetInt32("userId"), reader.GetString("name"), reader.GetInt32("RP")));
            }
            return list;
        }

        public bool IsUserCheckedIn(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT COUNT(*) FROM worktime WHERE userId=@userId AND checkOut IS NULL";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        public DateTime? GetCheckInTime(int userId)
        {
            string query = "SELECT CheckInTime FROM users WHERE UserId = @UserId AND IsWorking = 1";
            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            var result = cmd.ExecuteScalar();

            if (result != null && DateTime.TryParse(result.ToString(), out DateTime dt))
                return dt;

            return null;
        }

        public User GetUserProfile(int userId)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId, name, Role, Avatar FROM users WHERE userId=@userId";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32("userId"),
                    Name = reader.GetString("name"),
                    Role = reader.GetString("Role"),
                    Avatar = reader["Avatar"] != DBNull.Value ? (Image)reader["Avatar"] : null
                };
            }
            return null;
        }

        public void SaveReport(string rp, int participantCount, string userList, DateTime createdAt)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = @"INSERT INTO reports (RpType, ParticipantCount, Users, CreatedAt) 
                             VALUES (@rp, @participantCount, @users, @createdAt)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@rp", rp);
            cmd.Parameters.AddWithValue("@participantCount", participantCount);
            cmd.Parameters.AddWithValue("@users", userList);
            cmd.Parameters.AddWithValue("@createdAt", createdAt);
            cmd.ExecuteNonQuery();
        }

        public int GetUserIdByName(string name)
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            string query = "SELECT userId FROM users WHERE name = @name";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", name);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }

        public bool AddRpForUsers(List<int> userIds)
        {
            if (userIds.Count == 0) return false;

            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();

                string idList = string.Join(",", userIds);
                string query = $"UPDATE users SET RP = RP + 1 WHERE UserId IN ({idList})";
                using var cmd = new MySqlCommand(query, conn);
                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"RP 업데이트 중 오류 발생:\n{ex.Message}", "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

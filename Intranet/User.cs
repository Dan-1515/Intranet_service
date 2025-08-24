using System.Drawing;

namespace Intranet
{
    public class User
    {
        public int UserId { get; set; }  // INT 타입 그대로
        public string Name { get; set; }
        public string Role { get; set; }  // 역할 정보 추가

        public bool IsAdmin => Role != null &&
            (Role.Equals("관리자", StringComparison.OrdinalIgnoreCase) ||
             Role.Equals("고위직", StringComparison.OrdinalIgnoreCase) ||
             Role.Equals("간부직", StringComparison.OrdinalIgnoreCase));  // 관리자 여부 판단

        public Image Avatar { get; set; }

        public int RP { get; set; }

        public TimeSpan TotalWorkTime { get; set; }

        public bool IsWorking { get; set; }

        public string Display => $"{UserId} | {Name}";

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
    }
}

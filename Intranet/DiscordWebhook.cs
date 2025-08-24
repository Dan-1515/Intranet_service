using Intranet;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class DiscordWebhook
{
    private readonly string webhookUrl;
    private static readonly HttpClient httpClient = new HttpClient();

    public DiscordWebhook(string url)
    {
        webhookUrl = url ?? throw new ArgumentNullException(nameof(url));
    }

    public async Task SendEmbedAsync(string title, string description, int colorHex, string footerText)
    {
        var embed = new
        {
            title = title,
            description = description,
            color = colorHex,
            footer = new
            {
                text = footerText
            }
        };

        var payload = new
        {
            username = "보안국 로그",
            embeds = new[] { embed }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(webhookUrl, content);
        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            throw new Exception($"웹훅 전송 실패: {response.StatusCode}\n{errorText}");
        }
    }
    public async Task SendWorkLogAsync(string userName, bool isCheckedIn, User user, DateTime checkInTime, DateTime? checkOutTime)
    {
        string action = isCheckedIn ? "출근" : "퇴근";

        string description;

        if (isCheckedIn)
        {
            // 출근 로그
            description =
                $"**고유번호 : ** {user.UserId}\n\n" +
                $"**닉네임 : ** {userName}\n\n" +
                $"**상태 : ** {action}";
        }
        else
        {
            // 퇴근 로그
            TimeSpan workedTime = TimeSpan.Zero;
            if (checkOutTime.HasValue)
                workedTime = checkOutTime.Value - checkInTime;

            string workedTimeText = FormatTimeSpan(workedTime);

            description =
                $"**고유번호 : ** {user.UserId}\n\n" +
                $"**닉네임 : ** {userName}\n\n" +
                $"**상태 : ** {action}\n\n" +
                $"**총 출근시간 : ** {workedTimeText}";
        }

        string footer = $"전송 시각 : {DateTime.Now:yyyy-MM-dd HH:mm:ss} • ⓒ 2025 dadev";
        int color = isCheckedIn ? 0x00FF00 : 0xFF0000;

        await SendEmbedAsync("🕋 출퇴근 로그", description, color, footer);
    }
    private string FormatTimeSpan(TimeSpan timeSpan)
    {
        int days = timeSpan.Days;
        int hours = timeSpan.Hours;
        int minutes = timeSpan.Minutes;
        int seconds = timeSpan.Seconds;

        return $"{days}일 {hours}시간 {minutes}분 {seconds}초";
    }
}

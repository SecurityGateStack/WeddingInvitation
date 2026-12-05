using System.Globalization;

namespace WeddingInvitation.Components.Invitation;

public static class InvitationContent
{
    // نام‌ها: اول آیلین، سپس فرهاد
    public const string BrideName = "آیلین";
    public const string GroomName = "فرهاد";

    public const string CoupleTitle = $"{BrideName} و {GroomName}";
    public const string VenueName = "تالار رامونا";

    // ✅ آدرس اصلاح‌شده: تالار رامونا در خاوران تبریز
    public const string VenueAddress = "تبریز، خاوران، تالار پذیرایی رامونا";

    // ✅ لینک صحیح لوکیشن تالار رامونا (خاوران تبریز) در گوگل‌مپ
    public const string MapUrl =
        "https://www.google.com/maps/search/?api=1&query=38.016442,46.414164";
    public const string OpeningLine = "با خوشحالی از شما دعوت می‌کنیم در جشن پیوند و آغاز زندگی مشترکمان کنار ما باشید.";
    public const string ClosingLine = "حضور گرم شما این شب را کامل می‌کند.";

    public static readonly DateTimeOffset CeremonyAt =
        new(2026, 12, 18, 16, 0, 0, new TimeSpan(3, 30, 0));

    private static readonly PersianCalendar Calendar = new();

    private static readonly string[] Weekdays = ["یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه"];

    private static readonly string[] Months =
    [
        "", "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد",
        "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
    ];

    public static string BrideInitial => FirstLetter(BrideName);
    public static string GroomInitial => FirstLetter(GroomName);

    public static string CeremonyWeekday => Weekdays[(int)Calendar.GetDayOfWeek(CeremonyAt.DateTime)];
    public static string CeremonyDay => PersianDigits.Format(Calendar.GetDayOfMonth(CeremonyAt.DateTime));
    public static string CeremonyMonth => Months[Calendar.GetMonth(CeremonyAt.DateTime)];
    public static string CeremonyYear => PersianDigits.Format(Calendar.GetYear(CeremonyAt.DateTime));
    public static string CeremonyDateText => $"{CeremonyWeekday} {CeremonyDay} {CeremonyMonth} {CeremonyYear}";

    public static string CeremonyTimeText
    {
        get
        {
            var local = CeremonyAt.ToOffset(new TimeSpan(3, 30, 0));
            var hour = PersianDigits.Format(local.Hour);
            return local.Minute == 0
                ? hour
                : $"{hour}:{PersianDigits.Format(local.Minute, 2)}";
        }
    }

    private static string FirstLetter(string name)
    {
        var trimmed = name.Trim();
        return trimmed.Length == 0 ? string.Empty : trimmed[0].ToString();
    }
}
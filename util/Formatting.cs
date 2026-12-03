using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace NMaier.SimpleDlna.Utilities
{
  public static class Formatting
  {
    private static readonly Regex sanitizer = new Regex(
      @"\b(?:the|an?|ein(?:e[rs]?)?|der|die|das)\b",
      RegexOptions.IgnoreCase | RegexOptions.Compiled
      );

    private static readonly Regex trim = new Regex(
      @"\s+|^[._+)}\]-]+|[._+({\[-]+$",
      RegexOptions.Compiled
      );

    private static readonly Regex trimmore =
      new Regex(@"^[^\d\w]+|[^\d\w]+$", RegexOptions.Compiled);

    private static readonly Regex respace =
      new Regex(@"[.+]+", RegexOptions.Compiled);

    public static bool Booley(string maybeBoolean)
    {
      if (maybeBoolean == null) {
        throw new ArgumentNullException(nameof(maybeBoolean));
      }
      maybeBoolean = maybeBoolean.Trim();
      var sc = StringComparer.CurrentCultureIgnoreCase;
      return sc.Equals("yes", maybeBoolean) || sc.Equals("1", maybeBoolean) || sc.Equals("true", maybeBoolean);
    }

    /// <summary>
    ///   Formats a media duration as UPnP ContentDirectory requires for
    ///   res@duration: H+:MM:SS.FFF, total hours first. TimeSpan's own formats
    ///   don't fit: "g" writes the current culture's decimal separator (a
    ///   comma on an es-CO machine, "0:00:02,366"), and it and "c" both put
    ///   the days in front once a duration reaches 24 hours.
    /// </summary>
    public static string FormatDuration(this TimeSpan duration)
    {
      if (duration < TimeSpan.Zero) {
        throw new ArgumentOutOfRangeException(
          nameof(duration), duration, "Durations cannot be negative");
      }
      return string.Format(
        CultureInfo.InvariantCulture,
        "{0}:{1:D2}:{2:D2}.{3:D3}",
        duration.Ticks / TimeSpan.TicksPerHour,
        duration.Minutes,
        duration.Seconds,
        duration.Milliseconds);
    }

    public static string FormatFileSize(this long size)
    {
      if (size < 900) {
        return $"{size} B";
      }
      var ds = size / 1024.0;
      if (ds < 900) {
        return $"{ds:F2} KB";
      }
      ds /= 1024.0;
      if (ds < 900) {
        return $"{ds:F2} MB";
      }
      ds /= 1024.0;
      if (ds < 900) {
        return $"{ds:F3} GB";
      }
      ds /= 1024.0;
      if (ds < 900) {
        return $"{ds:F3} TB";
      }
      ds /= 1024.0;
      return $"{ds:F4} PB";
    }

    public static string GetSystemName()
    {
      var buf = Marshal.AllocHGlobal(8192);
      // This is a hacktastic way of getting sysname from uname ()
      if (SafeNativeMethods.uname(buf) != 0) {
        throw new ArgumentException("Failed to get uname");
      }
      var rv = Marshal.PtrToStringAnsi(buf);
      Marshal.FreeHGlobal(buf);
      return rv;
    }

    public static string StemCompareBase(this string name)
    {
      if (name == null) {
        throw new ArgumentNullException(nameof(name));
      }
	  return name;
      /*
      var san = trimmore.Replace(
        sanitizer.Replace(name, string.Empty),
        string.Empty).Trim();
      if (string.IsNullOrWhiteSpace(san)) {
        return name;
      }
      return san.StemNameBase();
	  */
    }

    public static string StemNameBase(this string name)
    {
      if (name == null) {
        throw new ArgumentNullException(nameof(name));
      }
	  return name;
      /*
      if (!name.Contains(" ")) {
        name = name.Replace('_', ' ');
        if (!name.Contains(" ")) {
          name = name.Replace('-', ' ');
        }
        name = respace.Replace(name, " ");
      }
      var ws = name;
      string wsprev;
      do {
        wsprev = ws;
        ws = trim.Replace(wsprev.Trim(), " ").Trim();
      } while (wsprev != ws);
      if (string.IsNullOrWhiteSpace(ws)) {
        return name;
      }
      return ws;
      */
    }
  }
}

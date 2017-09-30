using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace BingSaver
{
    class Program
    {
        private const string PingTestDestination = "8.8.8.8";
        private const string Category = "bing";  // 'bing': 0,'celebrity': 1,'animal': 2,'nature': 3,'hot': 4
        private static string BingAPIURL => $"http://az542455.vo.msecnd.net/{Category}/en-us";
        private const Style style = Style.Fit;

        static void Main(string[] args)
        {
            try
            {

                if (!ShouldUpdateImage())
                {
                    return;
                }

                if (!Ping(PingTestDestination))
                {
                    throw new Exception("No internet connection : ping failed");
                }

                var bingJSON = GetBingJson(BingAPIURL);
                var imagePath = GetSavePicture(bingJSON);
                SetWallpaper(imagePath, style);
            }
            catch
            {
                ShowError();
            }
        }

        private const string LastAccessDictionaryName = "LastAccess";
        private static bool ShouldUpdateImage()
        {
            DateTime savedTime = AppSettings.Load<DateTime>(LastAccessDictionaryName);
            if(savedTime == null || savedTime == DateTime.MinValue)
            {
                AppSettings.Save(LastAccessDictionaryName, DateTime.Now);
                return true;
            }
            if(savedTime.Date == DateTime.Now.Date)
            {
                return false;
            }
            return true;
        }

        private static void ShowError()
        {
            var doc = new XmlDocument();
            doc.LoadXml("<toast launch=\"developer-defined-string\"><visual><binding template=\"ToastGeneric\"><text>BingSaver - Network Problem</text><text>There was an error with downloading or saving the newest picture from Bing</text></binding></visual></toast>");
            var toast = new ToastNotification(doc);
            ToastNotificationManager.CreateToastNotifier("ToastDesktop").Show(toast);
        }

        private static bool Ping(string address)
        {
            var pingSender = new Ping();
            var reply = pingSender.Send(address);
            if (reply.Status == IPStatus.Success) return true;
            return false;
        }

        private static string GetSavePicture(List<Wallpaper> bingJSON)
        {
            string tempPath = string.Empty;
            var imageUrl = bingJSON[0].url;

            using (var webClient = new WebClient())
            {
                using (var stream = webClient.OpenRead(imageUrl))
                {
                    using (System.Drawing.Image img = System.Drawing.Image.FromStream(stream))
                    {
                        tempPath = Path.Combine(Path.GetTempPath(), "bingSaverwallpaper.bmp");

                        if (System.IO.File.Exists(tempPath))
                        {
                            System.IO.File.Delete(tempPath);
                        }

                        img.Save(tempPath, System.Drawing.Imaging.ImageFormat.Bmp);
                        return tempPath;
                    }
                }
            }
        }

        private static List<Wallpaper> GetBingJson(string bingAPIURL)
        {
            using (var webClient = new WebClient())
            {
                var json = webClient.DownloadString(bingAPIURL);
                return JsonConvert.DeserializeObject<List<Wallpaper>>(json);
            }
        }

        const int SPI_SETDESKWALLPAPER = 20;
        const int SPIF_UPDATEINIFILE = 0x01;
        const int SPIF_SENDWININICHANGE = 0x02;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        public enum Style : int
        {
            Tiled,
            Centered,
            Stretched,
            Fit = 10
        }

        public static void SetWallpaper(string tempPath, Style style)
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true);

            if (style == Style.Stretched)
            {
                key.SetValue(@"WallpaperStyle", 2.ToString());

                key.SetValue(@"TileWallpaper", 0.ToString());

            }

            if (style == Style.Centered)
            {
                key.SetValue(@"WallpaperStyle", 1.ToString());

                key.SetValue(@"TileWallpaper", 0.ToString());

            }

            if (style == Style.Tiled)
            {
                key.SetValue(@"WallpaperStyle", 1.ToString());

                key.SetValue(@"TileWallpaper", 1.ToString());

            }

            SystemParametersInfo(SPI_SETDESKWALLPAPER,
                0,
                tempPath,
                SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);

        }
    }
}

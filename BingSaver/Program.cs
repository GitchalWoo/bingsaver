using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BingSaver
{
    class Program
    {
        private const string BingUrl = "http://www.bing.com";
        private static string BingAPIURL => $"{BingUrl}/HPImageArchive.aspx?format=js&idx=0&n=1&mkt=pl-PL";
        private const Style style = Style.Fit;

        static void Main(string[] args)
        {
            if(!Ping(BingUrl))
            {
                return;
            }

            try
            {
                var bingJSON = GetBingJson(BingAPIURL);
                var imagePath = GetSavePicture(bingJSON);
                SetWallpaper(imagePath, style);
            }catch
            {

            }
        }

        private static bool Ping(string address)
        {
            try
            {
                var pingSender = new Ping();
                var reply = pingSender.Send(address);
                if (reply.Status == IPStatus.Success) return true;
            } catch
            {
            }
            return false;
        }

        private static string GetSavePicture(RootObject bingJSON)
        {
            string tempPath = string.Empty;
            var imageUrl = $"{BingUrl}{bingJSON.images[0].url}";

            using (var webClient = new WebClient())
            {
                using (var stream = webClient.OpenRead(imageUrl))
                {
                    using (System.Drawing.Image img = System.Drawing.Image.FromStream(stream))
                    {
                        tempPath = Path.Combine(Path.GetTempPath(), "wallpaper.bmp");

                        if(System.IO.File.Exists(tempPath))
                        {
                            System.IO.File.Delete(tempPath);
                        }

                        img.Save(tempPath, System.Drawing.Imaging.ImageFormat.Bmp);
                        return tempPath;
                    }
                }
            }
        }

        private static RootObject GetBingJson(string bingAPIURL)
        {
            using (var webClient = new WebClient())
            {
                var json = webClient.DownloadString(bingAPIURL);
                return JsonConvert.DeserializeObject<RootObject>(json);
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

        public static void SetWallpaper (string tempPath, Style style)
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

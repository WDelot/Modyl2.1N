using Microsoft.Win32;
using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace Modyl2._1N
{
    public partial class Form1 : Form
    {
        string[] products =
        {
            "SAMSUNG Galaxy A56 5G SM-A566 8/128GB Dual Sim Awesome Light Gray (SM-A566BZAAEUC)",
            "Миша LOGITECH G102 Lightsync USB Black (910-005823)",
            "MOTOROLA Edge 60 Pro 12/512GB Dazzling Bue (PB7X0069RS)"
        };

        public Form1()
        {
            SetBrowserEmulation();
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            Thread t1 = new Thread(() => SearchProduct(products[0], webBrowser1));
            Thread t2 = new Thread(() => SearchProduct(products[1], webBrowser2));
            Thread t3 = new Thread(() => SearchProduct(products[2], webBrowser3));

            t1.Start();
            t2.Start();
            t3.Start();
        }

        private void SearchProduct(string productName, WebBrowser browser)
        {
            string url =
                "https://www.foxtrot.com.ua/uk/search?query=" +
                Uri.EscapeDataString(productName);

            Invoke(new Action(() =>
            {
                browser.Navigate(url);
            }));

            try
            {
                string html;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add(
                        "User-Agent",
                        "Mozilla/5.0"
                    );

                    html = client.GetStringAsync(url).Result;
                }

                string price = FindPrice(html);

                Invoke(new Action(() =>
                {
                    listBox1.Items.Add("Товар: " + productName);

                    if (price != "")
                        listBox1.Items.Add("Ціна: " + price);
                    else
                        listBox1.Items.Add("Ціну не знайдено");

                    listBox1.Items.Add("----------------------------");
                }));
            }
            catch
            {
                Invoke(new Action(() =>
                {
                    listBox1.Items.Add("Товар: " + productName);
                    listBox1.Items.Add("Помилка отримання ціни");

                    listBox1.Items.Add("----------------------------");
                }));
            }
        }

        private string FindPrice(string html)
        {
            Match match;

            match = Regex.Match(html, "data-pricetip-price=\"([0-9.]+)\"");
            if (match.Success)
            {
                decimal price = Convert.ToDecimal(match.Groups[1].Value.Replace(".", ","));
                return String.Format("{0:N0} грн", price);
            }

            match = Regex.Match(html, "\"price\"\\s*:\\s*([0-9]+)");
            if (match.Success)
            {
                decimal price = Convert.ToDecimal(match.Groups[1].Value);
                return String.Format("{0:N0} грн", price);
            }
            match = Regex.Match(html, @"([0-9\s]+)\s*₴");
            if (match.Success)
            {
                return match.Groups[1].Value.Trim() + " грн";
            }

            return "";
        }

        private void SetBrowserEmulation()
        {
            try
            {
                string appName =
                    System.IO.Path.GetFileName(Application.ExecutablePath);

                Registry.SetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION",
                    appName,
                    11001,
                    RegistryValueKind.DWord
                );
            }
            catch
            {
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

namespace WebViewTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void printButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "PDFファイル (*.pdf)|*.pdf";
                openFileDialog.Title = "PDFファイルを選択してください";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string pdfPath = openFileDialog.FileName;
                    // WebView2の初期化
                    if (webView21.CoreWebView2 == null)
                    {
                        await webView21.EnsureCoreWebView2Async();
                    }
                    // PDFファイルをWebView2で表示
                    webView21.CoreWebView2.Navigate($"file:///{pdfPath.Replace("\\", "/")}");
                    // 表示完了後に印刷
                    webView21.CoreWebView2.NavigationCompleted += async (s, args) =>
                    {
                        var printSettings = webView21.CoreWebView2.Environment.CreatePrintSettings();
                        printSettings.ShouldPrintBackgrounds = true;
                        await webView21.CoreWebView2.PrintAsync(printSettings);
                    };
                }
            }
        }
    }
}

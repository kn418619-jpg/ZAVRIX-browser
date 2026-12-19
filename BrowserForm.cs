using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace ZAVRIX;

public class BrowserForm : Form
{
    private readonly TextBox address = new();
    private readonly WebView2 view = new();
    private readonly Button back = new() { Text = "‹", Width = 42 };
    private readonly Button forward = new() { Text = "›", Width = 42 };
    private readonly Button reload = new() { Text = "⟳", Width = 42 };
    private readonly Button home = new() { Text = "⌂", Width = 42 };
    private readonly Button go = new() { Text = "Go", Width = 54 };

    public BrowserForm()
    {
        Text = "ZAVRIX Browser";
        Width = 1200; Height = 780;
        MinimumSize = new Size(720, 480);
        BackColor = Color.FromArgb(17, 20, 29);
        ForeColor = Color.White;

        var bar = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(10), BackColor = Color.FromArgb(24, 29, 42) };
        var brand = new Label { Text = "ZAVRIX", ForeColor = Color.FromArgb(80, 170, 255), Font = new Font("Segoe UI", 15, FontStyle.Bold), AutoSize = true, Location = new Point(12, 14) };
        address.SetBounds(150, 12, 760, 34);
        address.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        address.Font = new Font("Segoe UI", 11);
        address.Text = "https://www.google.com";
        go.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        go.SetBounds(920, 12, 60, 34);
        home.SetBounds(1000, 12, 42, 34);
        reload.SetBounds(1045, 12, 42, 34);
        back.SetBounds(1090, 12, 42, 34);
        forward.SetBounds(1135, 12, 42, 34);
        foreach (var b in new[] { back, forward, reload, home, go })
        {
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(42, 52, 72); b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            bar.Controls.Add(b);
        }
        bar.Controls.Add(brand); bar.Controls.Add(address);
        Controls.Add(view); Controls.Add(bar);
        view.Dock = DockStyle.Fill;

        go.Click += (_, _) => Navigate();
        address.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { Navigate(); e.SuppressKeyPress = true; } };
        back.Click += (_, _) => { if (view.CanGoBack) view.GoBack(); };
        forward.Click += (_, _) => { if (view.CanGoForward) view.GoForward(); };
        reload.Click += (_, _) => view.Reload();
        home.Click += (_, _) => { address.Text = "https://www.google.com"; Navigate(); };
        view.NavigationCompleted += (_, _) => { if (view.Source != null) address.Text = view.Source.ToString(); };
        Load += async (_, _) =>
        {
            await view.EnsureCoreWebView2Async();
            view.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            view.CoreWebView2.Settings.IsStatusBarEnabled = true;
            view.CoreWebView2.Settings.AreDevToolsEnabled = true;
            Navigate();
        };
    }

    private void Navigate()
    {
        var input = address.Text.Trim();
        if (string.IsNullOrWhiteSpace(input)) return;
        if (!input.Contains("://"))
        {
            if (input.Contains('.') && !input.Contains(' '))
                input = "https://" + input;
            else
                input = "https://www.google.com/search?q=" + Uri.EscapeDataString(input);
        }
        if (Uri.TryCreate(input, UriKind.Absolute, out var uri))
            view.Source = uri;
    }
}

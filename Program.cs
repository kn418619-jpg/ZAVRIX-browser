using System;
using System.Windows.Forms;

namespace ZAVRIX;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new BrowserForm());
    }
}

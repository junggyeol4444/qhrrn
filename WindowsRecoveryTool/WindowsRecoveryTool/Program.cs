using System;
using System.Security.Principal;
using System.Windows.Forms;

namespace WindowsRecoveryTool
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!IsRunAsAdministrator())
            {
                MessageBox.Show(
                    "이 프로그램은 관리자 권한이 필요합니다.\n프로그램이 일부 기능만 제한적으로 동작합니다.",
                    "관리자 권한 필요",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new MainForm());
        }

        public static bool IsRunAsAdministrator()
        {
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

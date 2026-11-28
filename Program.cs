namespace BarangayQuest
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Disable maximize & resizing across every form in the application
            Application.Idle += (sender, e) =>
            {
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm.MaximizeBox)
                    {
                        frm.MaximizeBox = false;
                        frm.FormBorderStyle = FormBorderStyle.FixedSingle;
                    }
                }
            };

            Application.Run(new Form1());
        }
    }
}
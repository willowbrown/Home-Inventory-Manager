namespace Home_Inventory_Manager
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Global error handlers: show a friendly message instead of crashing.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex) ShowError(ex);
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open or create the database at:\n" + Database.FilePath +
                    "\n\n" + ex.Message, "Home Inventory Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form1());
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong:\n\n" + ex.Message,
                "Home Inventory Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

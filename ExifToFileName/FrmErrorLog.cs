using System;
using System.Windows;
using System.Windows.Input;

namespace ExifToFileName
{
    public partial class FrmErrorLog : Window
    {
        public FrmErrorLog()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        public void ShowDialog(Window owner, string errorLogText)
        {
            Owner = owner;
            TBLog.Text = errorLogText;
            TBLog.CaretIndex = 0;
            TBLog.ScrollToHome();
            ShowDialog();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        // esc => konec formu
        private void FrmErrorLog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
        }
    }
}

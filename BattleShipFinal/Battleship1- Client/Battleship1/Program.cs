using System;
using System.Windows.Forms;

namespace Battleship1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form2 form2 = new Form2(); // Pass the Form1 instance to Form2
            form2.ShowDialog();

            if (form2.DialogResult == DialogResult.OK) //Check if the login was successful
            {
                Application.Run(); // Only run Form1 if Form2 was successful.
            }

        }
    }
}
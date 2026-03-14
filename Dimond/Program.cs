using System.Windows.Forms;
using Dimond.Authorizations;

namespace Dimond
{
    internal static class Program
    {
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Authorization());
            //Application.Run(new Registration());
            Application.Run(new DatabaseProducts());
            Application.Run(new DatabaseWorker());

        }
    }
}

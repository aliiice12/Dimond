using System;
using System.Windows.Forms;
using Dimond.Database;

namespace Dimond.Authorizations
{
    public partial class Authorization : Form
    {
        public Authorization()
        {
            InitializeComponent();
            enter.Click += enter_Click;
        }
        private void enter_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            bool userFound = false;
            using (DBWorkers db = new DBWorkers())
            {
                foreach (Worker w in db.Workers)
                {
                    if (w.Login == login && w.Password == password)
                    {
                        userFound = true;
                        break;
                    }
                }
            }
        }

    }
}

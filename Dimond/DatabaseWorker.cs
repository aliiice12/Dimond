using Dimond.Database;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Dimond
{
    public partial class DatabaseWorker : Form
    {
        private DataGridView dgvWorkers;
        public DatabaseWorker()
        {
            InitializeComponent();
            CreateDataGridView();
            RefreshDataGridView();
        }
        private void CreateDataGridView()
        {
            dgvWorkers = new DataGridView
            {
                Location = new Point(12, 12),
                Size = new Size(500, 500),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,

            };
            dgvWorkers.ColumnHeadersDefaultCellStyle.BackColor = Color.Blue;
            dgvWorkers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Controls.Add(dgvWorkers); // добавление таблицы на форму
        }
        private List<Worker> GetWorkersFromDatabase()//метод получения информации о рабочих через бд
        {
            using (DBWorkers db = new DBWorkers())
            {
                return db.Workers.ToList();
            }
        }
        private void RefreshDataGridView()
        {
            var workers = GetWorkersFromDatabase();
            dgvWorkers.DataSource = null;
            dgvWorkers.DataSource = workers;

        }
    }
}

using Club_Start.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Club_Start.Forms
{
    public partial class UpdateAttendance : Form
    {
        public Sportsmens SelectedSportsman { get; set; }
        public Coaches SelectedCoach { get; set; }
        public string EditType { get; set; }
        public UpdateAttendance(string editType, object value)
        {
            InitializeComponent();
            EditType = editType;

            if (editType == "sportsman")
            {
                this.Text = "Выбор спортсмена";
                label1.Text = "Выберите спортсмена:";
                LoadSportsmen(value);
                comboBox1.Visible = true;
                comboBox2.Visible = false;
            }
            else if (editType == "coach")
            {
                this.Text = "Выбор тренера";
                label1.Text = "Выберите тренера:";
                LoadCoaches(value);
                comboBox1.Visible = false;
                comboBox2.Visible = true;
            }
        }


        private void LoadSportsmen(object value)
        {
            var sportsmen = new List<Sportsmens>();
            var currentSportsman = value as Sportsmens;

            using var conn = new SQLiteConnection($"Data Source={ClubDatabase.ConnectionString}");
            conn.Open();

            string query = "SELECT sp_id, name, surname, last_name, birth, parent_phone FROM Sportsmen";
            using var cmd = new SQLiteCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                sportsmen.Add(new Sportsmens
                {
                    Id = Convert.ToInt32(reader["sp_id"]),
                    Name = reader["name"].ToString(),
                    Surname = reader["surname"].ToString(),
                    Last_Name = reader["last_name"].ToString(),
                    Birth_Date = Convert.ToDateTime(reader["birth"]),
                    Parent_Phone = reader["parent_phone"].ToString()
                });
            }

            comboBox1.DataSource = sportsmen;
            comboBox1.DisplayMember = "FullName";
            comboBox1.SelectedItem = sportsmen.FirstOrDefault(s => s.Id == currentSportsman.Id);

        }        
        private void LoadCoaches(object value)
        {
            var coaches = new List<Coaches>();
            var currentCoach = value as Coaches;

            using var conn = new SQLiteConnection($"Data Source={ClubDatabase.ConnectionString}");
            conn.Open();

            string query = "SELECT co_id, name, surname, last_name, specialization FROM Coaches";
            using var cmd = new SQLiteCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                coaches.Add(new Coaches
                {
                    Id = Convert.ToInt32(reader["co_id"]),
                    Name = reader["name"].ToString(),
                    Surname = reader["surname"].ToString(),
                    Last_Name = reader["last_name"].ToString(),
                    Specializtion = reader["specialization"].ToString()
                });
            }

            comboBox2.DataSource = coaches;
            comboBox2.DisplayMember = "FullName";
            comboBox2.SelectedItem = coaches.FirstOrDefault(c => c.Id == currentCoach.Id);
        }
        private void BtnChangeSport_Click(object sender, EventArgs e)
        {
            if (EditType == "sportsman")
            {
                SelectedSportsman = (Sportsmens)comboBox1.SelectedItem;
            }
            else if (EditType == "coach")
            {
                SelectedCoach = (Coaches)comboBox2.SelectedItem;
            }
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
            this.Dispose();
        }
    }
}
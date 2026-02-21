using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Club_Start.Services
{
    public class UpdateData
    {
        public static void UpdateDataInBase(object data)
        {
            using var conn = new SQLiteConnection($"Data Source={ClubDatabase.ConnectionString}");
            conn.Open();

            if (data is Attendances attendance)
            {
                // Получаем ID из объектов (с проверкой на null)
                int sportsmenId = attendance.Sportsman_id?.Id ?? 0;
                int coachId = attendance.Coach_id?.Id ?? 0;

                string sql = @"
                    UPDATE Attendances 
                    SET sportsmen_id = @sportsmen_id,
                        coach_id = @coach_id,
                        training_date = @training_date,
                        attended = @attended
                    WHERE at_id = @id";

                using var cmd = new SQLiteCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", attendance.Id);
                cmd.Parameters.AddWithValue("@sportsmen_id", sportsmenId);
                cmd.Parameters.AddWithValue("@coach_id", coachId);
                cmd.Parameters.AddWithValue("@training_date", attendance.Training_Date.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@attended", attendance.Attended ? "Был" : "Не был");

                int rowsAffected = cmd.ExecuteNonQuery();
            }
        }
    }
}
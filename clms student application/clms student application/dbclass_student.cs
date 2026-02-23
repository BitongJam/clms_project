using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace clms_student_application
{
    class dbclass_student
    {
        //string constr = "server=192.168.131.139;port=3306;username=cap2;password=;database=db_capsv2";
        //string constr = "server=localhost;port=3306;username=root;password=;database=db_capsv2";
        string constr = Program.defconstr;
        MySqlConnection con;
        MySqlCommand cmd;
        MySqlDataReader reader;

        #region check
        public bool checkCLScreenLockStatus(string Comlab)
        {
       
            bool active = true;
            string query = "SELECT * FROM tbl_lab WHERE name=@Comlab AND ScreenActive='false'";
            MySqlDataReader reader;
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@Comlab", Comlab);
               
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        active = false;
                    }
                    con.Close();

                }
            }
            return active;

        }
        public bool checkRegisterUnit(string labNum, string unit)
        {
            bool available = true;
            string query = "SELECT * FROM tbl_unitregister WHERE labNumber=@labNumber AND pcName=@pcName";
            MySqlDataReader reader;
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@labNumber", labNum);
                    cmd.Parameters.AddWithValue("@pcName", unit);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string checkValu = reader.GetString("pcName");
                        available = false;
                    }
                    con.Close();

                }
            }
            return available;
        }
        public bool checkOverrideCode(string code) {
            bool availble = false;
                
            string query = "SELECT COUNT(*) FROM `tbl_override` WHERE Code=@code";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@code", code);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) {
                        availble = true;
                    }
                    con.Close();
                }
            }
            return  availble;
        }
        public bool checkOverrideCodeNull() {
            bool NumNull = false;

            string query = "SELECT COUNT(*) FROM `tbl_override`";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    int num = int.Parse(cmd.ExecuteScalar().ToString());
                    if (num == 0) {
                        NumNull = true;
                    };
                }
            }
            return NumNull;
        }

        public bool checkConnectionString(string connectionString)
        {
            bool result = false;
            try
            {
                con = new MySqlConnection(connectionString);
                con.Open();
                con.Close();
                result = true;
            }
            catch
            {
                result = false;
            }

            return result;
        }
        public bool checkUnitIFRegisteredToTheDB(string macAddress)
        {
            bool available = true;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress=@macAddress";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        available = false;
                    }
                    con.Close();
                }
            }
            return available;

        }

        public string checkScheduledAndReturnCourseCode(string id, string laboratory, string currentTime, string currentDate)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_studentschedule WHERE (@currentTime BETWEEN timeIn AND timeOut)" +
                " AND (@currentDate BETWEEN dateFrom AND dateTo) AND id=@id AND laboratory=@laboratory";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@currentTime", currentTime);
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);

                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("courseCode");
                    }
                    reader.Close();
                }
            }

            return retVal;

        }
        public bool checkIfTheProfessorAlreadyLogin(string courseCode, string action)
        {
            bool exist = false;
            string query = "SELECT * FROM tbl_workstationlog WHERE dateLog = CURDATE() AND stationName='Faculty PC'" +
                " AND courseCode=@courseCode AND action=@action";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@action", action);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }
                }
            }
            return exist;
        }

        public bool checkIfTheProfessorLogout(string courseCode, string currentDate, string action)
        {
            bool exist = false;
            string query = "SELECT * FROM tbl_workstationlog WHERE courseCode=@courseCode AND dateLog=@dateLog AND action=@action";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@dateLog", currentDate);
                    cmd.Parameters.AddWithValue("@action", action);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }

                }
            }
            return exist;
        }
        public bool checkScheduleMeetingClass(string courseCode, string currentDate, string currentTime, string comLab)
        {
            string query = "SELECT * FROM tbl_meetingschedule WHERE unqCode=@unqCode AND (@currentDate BETWEEN dateFrom AND dateTo)" +
                " AND (@currentTime BETWEEN timeIn AND timeOut) AND computerLab=@laboratory";
            bool exist = false;
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", courseCode);
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.Parameters.AddWithValue("@currentTime", currentTime);
                    cmd.Parameters.AddWithValue("@laboratory", comLab);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }
                    con.Close();
                }
            }
            return exist;
        }
        #endregion

        #region register
        public void registerUnitStudent(string macAddress, string labNumber, string pcName)
        {
            string query = "INSERT INTO tbl_unitregister(macAddress,labNumber,pcName) VALUES(@macAddress,@labNumber,@pcName)";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    cmd.Parameters.AddWithValue("@labNumber", labNumber);
                    cmd.Parameters.AddWithValue("@pcName", pcName);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

            }

        }
        #endregion

        #region return
        public DateTime returnEndTimeOfThisCourse(string courseCode)
        {
            string retVal = string.Empty;
            //string query = "SELECT * FROM tbl_studentschedule WHERE courseCode=@courseCode";
            string query = "SELECT * FROM tbl_classschedule WHERE courseCode = @courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    MySqlDataReader reader;

                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("timeOut");
                    }

                }
            }
            return DateTime.Parse(retVal);
        }
        public string returnUnitPcName(string macAddress)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress=@macAddress";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("pcName");
                    }
                }
            }

            return retVal;
        }

        public string returnUnitLabName(string macAddress)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress=@macAddress";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("labNumber");
                    }
                }
            }

            return retVal;
        }

        public string returnStudentName(string idNumber)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_studentschedule WHERE id=@id";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", idNumber);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("name");
                    }
                }
            }
            return retVal;
        }
        #endregion

        #region display
        public DataTable displayComputerLaboratoryName()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM tbl_lab";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }
        #endregion

        #region log
        public void logWorkstation(string stationName, string computerLab, string dateLog, string timeLog, string courseCode, string idNumber, string name, string action)
        {
            string query = "INSERT INTO tbl_workstationlog(stationName,computerLabName,dateLog,timeLog,courseCode,idNumber,name,action) " +
                "VALUES(@stationName,@computerLabName,@dateLog,@timeLog,@courseCode,@idNumber,@name,@action)";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@stationName", stationName);
                    cmd.Parameters.AddWithValue("@computerLabName", computerLab);
                    cmd.Parameters.AddWithValue("@dateLog", dateLog);
                    cmd.Parameters.AddWithValue("@timeLog", timeLog);
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@idNumber", idNumber);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        #endregion


        public string identifySitNumberOfStudentInsidetheClass(string courseCode, string idNumber)
        {
            //Identify the Sit Number of the Student in the class base on name order
            string result = String.Empty;
            var sql = "WITH sitNumber AS (SELECT ROW_NUMBER() OVER (ORDER BY name) row_num,id,name " +
                "FROM tbl_studentschedule WHERE courseCode=@courseCode) " +
                "SELECT row_num,id,name FROM sitNumber WHERE id = @idNumber";

            using (con = new MySqlConnection(constr))
            {
                using (cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@idNumber", idNumber);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        result = reader.GetString("row_num");
                    }
                    con.Close();
                }
            }
            return result;
        }

    }
}

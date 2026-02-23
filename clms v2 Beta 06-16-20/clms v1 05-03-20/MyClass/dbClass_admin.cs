using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace clms_v1_05_03_20.MyClass
{
    public class dbClass_admin
    {
        public MySqlConnection con;
        //static string constr = "server=192.168.131.139;port=3306;username=cap2;password=;database=db_capsv2";
        //static public string constr = "server=localhost;port=3306;username=root;password=;database=db_capsv2";
        static public string constr = Program.defconstr;



        #region register

        public void registerDepartment(string DepartmentName)
        {
            string query = "INSERT INTO tbl_department(name) VALUES(@name)";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@name", DepartmentName);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }

        public void registerClassSchedule(string facultyID, string subjectTitle, string subjectCode, string computerLab, string sem, string term, string daySched, string timeIn, string timeOut, string dateFrom, string dateTo)
        {
            string query = "INSERT INTO tbl_classSchedule(facultyidnum,subjectTitle,courseCode,computerLab,sem,term,daySched,timeIn,timeOut,dateFrom,dateTo)" +
                " VALUES(@facultyidnum,@subjectTitle,@courseCode,@computerLab,@sem,@term,@daySched,@timeIn,@timeOut,@dateTimeFrom,@dateTimeTo)";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@facultyidnum", facultyID);
                    cmd.Parameters.AddWithValue("@subjectTitle", subjectTitle);
                    cmd.Parameters.AddWithValue("@courseCode", subjectCode);
                    cmd.Parameters.AddWithValue("@computerLab", computerLab);
                    cmd.Parameters.AddWithValue("@sem", sem);
                    cmd.Parameters.AddWithValue("@term", term);
                    cmd.Parameters.AddWithValue("@daySched", daySched);
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateTimeFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@dateTimeTo", dateTo);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }

        public void registerFacultyAccount(string name, string idnumber, string position, string department, string rfid)
        {
            string query = "INSERT INTO tbl_facultyacc(name,idNumber,position,department,rfidCode) VALUES(@name,@idnumber,@position,@department,@rfidCode)";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@idnumber", idnumber);
                    cmd.Parameters.AddWithValue("@position", position);
                    cmd.Parameters.AddWithValue("@department", department);
                    cmd.Parameters.AddWithValue("@rfidCode", rfid);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }
        public void registerAdmin(string username, string EncryptPass, string name, string id)
        {
            string query = "INSERT INTO tbl_adminacc(username,password,name,id) values(@username,@password,@name,@id)";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", EncryptPass);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }

        public void registerComputerLab(string computerLaboratoryNumber)
        {
            string name = "CL-" + computerLaboratoryNumber;
            string query = "INSERT INTO tbl_lab(number,name,ScreenActive) VALUES(@number,@name,'true')";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@number", computerLaboratoryNumber);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        public void registerMeetingSchedule(string name, string dateFrom, string dateTo, string timeIn, string timeOut, string course, string CollegeDepartment, string laboratory, string purpose)
        {
            string query = "INSERT INTO tbl_meetingschedule(name,dateFrom,dateTo,timeIn,timeOut,courseCode,colDept,computerLab,purpose) " +
                "VALUES(@name,@dateFrom,@dateTo,@timeIn,@timeOut,@course,@colDpt,@laboratory,@purpose)";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@dateTo", dateTo);
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@course", course);
                    cmd.Parameters.AddWithValue("@colDpt", CollegeDepartment);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);
                    cmd.Parameters.AddWithValue("@purpose", purpose);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }


        #endregion

        #region return
        public string returnOvverideScrnLckCode()
        {
            string code = string.Empty;
            string query = "SELECT * FROM tbl_override";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        code = reader.GetString("Code");
                    }
                }
            }
            return code;
        }
        public string returnDaySchedule(string timeIn, string dateFrom, string timeOut, string dateto)
        {
            string daysched = string.Empty;
            string query = "SELECT * FROM tbl_classschedule WHERE((@timeIn BETWEEN timeIn AND timeOut) " +
                "AND(@dateFrom BETWEEN dateFrom AND dateTo)) " +
                "OR ((@timeOut BETWEEN timeIn AND timeOut) " +
                "AND(@dateTo BETWEEN dateFrom AND dateTo))";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateTo", dateto);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        daysched = reader.GetString("daySched");
                    }
                    reader.Close();
                }
            }
            return daysched;
        }
        public DataTable returnFaucltyID()
        {
            return null;
        }
        public DataTable returnAllFacultyName()
        {
            DataRow dr;


            MySqlConnection con = new MySqlConnection(constr);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("select name from tbl_facultyacc", con);
            MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            dr = dt.NewRow();
            dt.Rows.InsertAt(dr, 0);

            return dt;

        }

        public DataTable returnAdminDetailss(string username)
        {
            DataTable dt = new DataTable();
            string query = "SELECT unqCode,cast(username as char),password,name,id FROM tbl_adminacc WHERE username=@username";
            // string name, id, usrnme, pswrd;
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@username", username);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }

        public string returnAdminID(string username, string password)
        {
            string query = "SELECT * FROM tbl_adminacc WHERE username=@username AND password = @password";
            string valReturn = string.Empty;
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);


                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        valReturn = reader.GetString("id");
                    }
                    reader.Close();
                }
            }
            return valReturn;
        }

        public string returnAdminName(string username, string password)
        {
            string query = "SELECT * FROM tbl_adminacc WHERE username=@username AND password=@password";
            string value = string.Empty;
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        value = reader.GetString("name");
                    }
                    reader.Close();
                }
            }
            return value;
        }

        public string returnCountOfAdminAcct()
        {
            string retVal = string.Empty;
            //try {

            string query = "SELECT COUNT(*) FROM tbl_adminacc";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("count(*)");
                    }
                    reader.Close();
                }
            }

            //}
            //catch(Exception x)
            //         {
            //	MessageBox.Show(x.Message);
            //         }
            return retVal;
        }

        public string returnCountCurrentActiveSchedules()
        {
            //Both Meeting and Class
            int countClass = 0, countMeeting = 0;
            string queryClass = "SELECT COUNT(*) FROM tbl_classschedule WHERE (CURDATE() BETWEEN dateFrom AND dateTo)";
            string queryMeeting = "SELECT COUNT(*) FROM tbl_meetingschedule WHERE (CURDATE() BETWEEN dateFrom AND dateTo)";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = queryClass;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        countClass = Int32.Parse(reader.GetString("COUNT(*)"));
                    }
                    con.Close();
                    con.Open();
                    cmd.CommandText = queryMeeting;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        countMeeting = Int32.Parse(reader.GetString("COUNT(*)"));
                    }
                    con.Close();
                }
            }
            int Total = countClass + countMeeting;
            return Total.ToString();
        }

        public string returnCountFaculty()
        {
            string retVal = string.Empty;
            string query = "SELECT COUNT(*) FROM tbl_facultyacc";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("COUNT(*)");
                    }
                    con.Close();
                }
            }
            return retVal;
        }

        #endregion

        #region display

        public DataTable displayComLabScreenStatus()
        {
            DataTable dt = new DataTable();
            string query = "SELECT name,ScreenActive FROM tbl_lab";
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

        public DataTable displayAllAdminAccount()
        {
            DataTable dt = new DataTable();
            string query = "SELECT username as 'Username',name as 'Name',id as 'ID Number' FROM tbl_adminacc";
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
        public DataTable displayAllRegisterUnits()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM tbl_unitregister";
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

        public DataTable displayAllLaboratory()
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
        public DataTable displayAllFacultyAccount()
        {
            DataTable dt = new DataTable();

            string query = "SELECT idNumber as 'ID Number',name as 'Name',position as 'Position',department as 'Department' FROM tbl_facultyacc";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlDataAdapter adpter = new MySqlDataAdapter(query, con))
                {
                    adpter.Fill(dt);

                }
                con.Close();
            }
            return dt;

        }

        public DataTable displayAllDepartmentName()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM tbl_department";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlDataAdapter adpter = new MySqlDataAdapter(query, con))
                {
                    adpter.Fill(dt);
                }
                con.Close();
            }

            return dt;
        }

        public DataTable displayAllClassSchedule()
        {
            DataTable dt = new DataTable();

            string query = "SELECT courseCode as 'Course Code',subjectTitle as 'Subject Title',facultyidNum as 'Faculty ID',computerLab as 'Computer Laboratory',daysched as 'Day Sched',timeIn as 'Time In',timeOut as 'Time Out',dateFrom as 'From',dateTo as 'To'" +
                " FROM tbl_classschedule ORDER BY unqCode DESC";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, con))
                {
                    adapter.Fill(dt);
                }
                con.Close();
            }

            return dt;
        }

        public DataTable displayCurrentClassSchedules()
        {
            DataTable dt = new DataTable();

            string query = "SELECT courseCode as 'Course Code',subjectTitle as 'Subject Title',facultyidNum as 'Faculty ID',computerLab as 'Computer Laboratory',daysched as 'Day Sched',timeIn as 'Time In',timeOut as 'Time Out',dateFrom as 'From',dateTo as 'To'" +
                "FROM tbl_classschedule WHERE CURDATE() BETWEEN dateFrom AND dateTo ORDER BY unqCode DESC";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, con))
                {
                    adapter.Fill(dt);
                }
                con.Close();
            }

            return dt;
        }

        public DataTable displayLabName()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM tbl_lab";
            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlDataAdapter adpter = new MySqlDataAdapter(query, con))
                {
                    adpter.Fill(dt);
                }
                con.Close();
            }
            return dt;
        }

        //public DataTable displayCurrentSchedules(string currentDate) {
        //	DataTable dt = new DataTable();
        //	string query = "SELECT subjectTitle,courseCode,daysched,timeIn,timeOut,dateFrom,dateTo FROM tbl_classschedule " +
        //		"WHERE @currentDate BETWEEN dateFrom AND dateTo";

        //	using (con = new MySqlConnection(constr))
        //          {
        //		using (MySqlDataAdapter da = new MySqlDataAdapter(query, con)) {
        //			con.Open();
        //			da.SelectCommand.Parameters.AddWithValue("@currentDate", currentDate);
        //			da.Fill(dt);
        //			con.Close();
        //		}
        //          }
        //		return dt;
        //}

        public DataTable displayTodaysAttendanceLogs(string currentDate)
        {
            DataTable dt = new DataTable();
            string query = "SELECT idnumber as 'ID Number',name as 'Name',computerLabName as 'Computer Laboratory' FROM tbl_workstationlog WHERE dateLog=@dateLog";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@dateLog", currentDate);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }

        public DataTable displayAllMeetingSchedules()
        {
            string query = "SELECT unqCode as 'Code',courseCode as 'Subject',colDept as 'Department',timeIn as 'Time In',timeOut as 'Time Out' ,dateFrom as 'Date From',dateTo as 'Date To',name as 'Faculty Name' FROM tbl_meetingschedule ORDER BY unqCode DESC";
            DataTable dt = new DataTable();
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

        public DataTable displayCurrentMeetingSchedule()
        {
            string query = "SELECT unqCode as 'Code',courseCode as 'Subject',colDept as 'Department',timeIn as 'Time In',timeOut as 'Time Out' ,dateFrom as 'Date From',dateTo as 'Date To',name as 'Faculty Name' " +
                "FROM tbl_meetingschedule WHERE CURDATE() BETWEEN dateFrom AND dateTo ORDER BY unqCode DESC";
            DataTable dt = new DataTable();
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

        #region Check
        //Test Checking For dateFrom dateTo, TimeIn,TimeOut, daySched

        //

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
        public bool checkIfAdminAcctExist(string username, string EncryptPass)
        {
            string query = "SELECT * FROM tbl_adminacc WHERE username = @username AND password = @password";
            bool exist = false;

            using (con = new MySqlConnection(constr))
            {
                con.Open();
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", EncryptPass);
                    cmd.ExecuteNonQuery();
                    DataTable dt = new DataTable();
                    MySqlDataAdapter adpter = new MySqlDataAdapter(cmd);
                    adpter.Fill(dt);
                    con.Close();

                    int i = Convert.ToInt32(dt.Rows.Count.ToString());
                    if (i <= 0)
                    {
                        exist = false;

                    }
                    else
                    {
                        exist = true;
                    }

                }
            }

            return exist;
        }

        public bool checkIfMeetingScheduleisAvailableDate(string Date)
        {
            bool exist = false;
            string query = "SELECT * FROM tbl_meetingschedule WHERE @date BETWEEN dateFrom AND dateTo";
            DataTable dt = new DataTable();
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@date", Date);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }
                    reader.Close();
                }
            }
            return exist;
        }

        public bool checkIfMeetingScheduleIsAvailableTimeInDateSelected(string time, string date)
        {
            bool exist = false;
            string query = "SELECT * FROM tbl_meetingschedule WHERE (@time BETWEEN timeIn AND timeOut) AND (@date BETWEEN dateFrom AND dateTo)";
            DataTable dt = new DataTable();
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@time", time);
                    cmd.Parameters.AddWithValue("@date", date);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }
                    reader.Close();
                }
            }
            return exist;

        }

        public bool checkIfClassScheduleIsAvailableDate(string Date)
        {
            bool exist = false;
            string query = "SELECT * FROM tbl_classschedule WHERE @date BETWEEN dateFrom AND dateTo";
            DataTable dt = new DataTable();
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@date", Date);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        exist = true;
                    }
                    reader.Close();
                }
            }
            return exist;

        }

        /*MAin Use FOr checking the schedule*/
        //public bool checkIfClassScheduleIsAvailableTimeInDateSelected(string timeIn,string dateFrom,string timeOut,string dateto,string sem,string term) {
        //	bool exist = false;
        //	string query = "SELECT * FROM tbl_classschedule WHERE((@timeIn BETWEEN timeIn AND timeOut) " +
        //		"AND(@dateFrom BETWEEN dateFrom AND dateTo)) " +
        //		"OR((@timeOut BETWEEN timeIn AND timeOut) " +
        //		"AND(@dateto BETWEEN dateFrom AND dateTo)) " +
        //		"AND(sem = @sem AND term = @term)";
        //	DataTable dt = new DataTable();
        //	using (con = new MySqlConnection(constr))
        //	{
        //		using (MySqlCommand cmd = con.CreateCommand())
        //		{
        //			con.Open();
        //			cmd.CommandText = query;
        //			cmd.Parameters.AddWithValue("@timeIn", timeIn);
        //			cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
        //			cmd.Parameters.AddWithValue("@timeOut", timeOut);
        //			cmd.Parameters.AddWithValue("@dateto", dateto);
        //			cmd.Parameters.AddWithValue("@sem", sem);
        //			cmd.Parameters.AddWithValue("@term", term);
        //			MySqlDataReader reader;
        //			reader = cmd.ExecuteReader();
        //			while (reader.Read())
        //			{
        //				exist = true;
        //			}
        //			reader.Close();
        //		}
        //	}
        //	return exist;

        //}

        /*Testing stage checking schedule query*/
        public bool checkClassSchedule(string timeIn, string dateFrom, string timeOut, string dateto, string sem, string term, String[] days)
        {
            bool available = true, quer1avai = false, query2avai = false;
            string daysched = string.Empty;
            MySqlDataReader reader;
            /*Checking with sem and term*/
            string query1 = "SELECT * FROM tbl_classschedule WHERE (@timeIn BETWEEN timeIn AND timeOut) " +
                "AND (@dateFrom BETWEEN dateFrom AND dateTo) AND sem=@sem AND term =@term";
            string query2 = "SELECT * FROM tbl_classschedule WHERE (@timeOut BETWEEN timeIn AND timeOut) " +
                "AND (@dateto BETWEEN dateFrom AND dateTo) AND sem=@sem AND term =@term";



            //Check Query 1
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@sem", sem);
                    cmd.Parameters.AddWithValue("@term", term);

                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        quer1avai = true;
                        daysched = reader.GetString("daySched");
                    }
                    con.Close();
                }
            }
            //Check Query 2
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query2;
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateto", dateto);
                    cmd.Parameters.AddWithValue("@sem", sem);
                    cmd.Parameters.AddWithValue("@term", term);

                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        query2avai = true;
                        daysched = reader.GetString("daySched");
                    }
                    con.Close();
                }
            }

            if (quer1avai == true || query2avai == true)
            {

                string[] d = daysched.Split(' ').Select(str => str.Trim()).ToArray();
                foreach (string i in d)
                {
                    foreach (string j in days)
                    {
                        if (i == j)
                        {
                            Console.WriteLine("days from DB: " + j + " Inputed Days: " + i);
                            available = false;
                            break;
                        }
                    }
                }

            }
            return available;
        }
        /*--To check class schedule using dateFrom and To, timeIn and Out,Laboratory--*/
        public bool checkClassScheduleOnlyTimeAndDate(string dateFrom, string dateTo, string timeIn, string timeOut, string computerLab)
        {
            bool query1Avai = true, query2Avai = true, available = true;
            MySqlDataReader reader;
            string query1 = "SELECT * FROM tbl_classschedule WHERE (@timeIn BETWEEN timeIn AND timeOut) AND (@dateFrom BETWEEN dateFrom AND dateTo) AND computerLab = @computerLab";
            string query2 = "SELECT * FROM tbl_classschedule WHERE (@timeOut BETWEEN timeIn AND timeOut) AND (@dateTo BETWEEN dateFrom AND dateTo) AND computerLab = @computerLab";

            /*--Check Query 1--*/
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@computerLab", computerLab);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        //string check = reader.GetBoolean
                        query1Avai = false;
                    }
                    con.Close();
                }
            }
            /*--Check Query 2--*/
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query2;
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateTo", dateTo);
                    cmd.Parameters.AddWithValue("@computerLab", computerLab);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        query2Avai = false;
                        //query2Avai = reader.GetBoolean("unqCode");
                    }
                    con.Close();
                }
            }

            if (query1Avai == true && query2Avai == true)
            {
                available = true;
            }
            else
            {
                available = false;
            }
            return available;
        }
        /*To check class schedule with date, Time and Days*/
        public bool checkClassScheduleOnlyTimeDateDay(string timeIn, string dateFrom, string timeOut, string dateto, String[] days, string laboratory)
        {
            bool available = true, quer1avai = false, query2avai = false;
            string daysched = string.Empty;
            MySqlDataReader reader;
            /*Checking with sem and term*/
            string query1 = "SELECT * FROM tbl_classschedule WHERE (@timeIn BETWEEN timeIn AND timeOut) " +
                "AND (@dateFrom BETWEEN dateFrom AND dateTo) AND computerLab=@laboratory";
            string query2 = "SELECT * FROM tbl_classschedule WHERE (@timeOut BETWEEN timeIn AND timeOut) " +
                "AND (@dateto BETWEEN dateFrom AND dateTo) AND computerLab=@laboratory";



            //Check Query 1
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        quer1avai = true;
                        daysched = reader.GetString("daySched");
                    }
                    con.Close();
                }
            }
            //Check Query 2
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query2;
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateto", dateto);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        query2avai = true;
                        daysched = reader.GetString("daySched");
                    }
                    con.Close();
                }
            }

            if (quer1avai == true || query2avai == true)
            {

                string[] d = daysched.Split(' ').Select(str => str.Trim()).ToArray();
                //foreach (string i in d)
                //{
                //    foreach (string j in days)
                //    {
                //        if (i == j)
                //        {

                //            Console.WriteLine("days from DB: " + j + " Inputed Days: " + i);
                //            available = false;
                //            break;


                //        }
                //        else if (string.IsNullOrWhiteSpace(i) || string.IsNullOrWhiteSpace(j))
                //        {
                //            b
                //        }
                //    }
                //}

                for (int i = 0; i <= d.Length - 2; i++)
                {
                    for (int j = 0; j <= days.Length - 2; j++)
                    {
                        if (d[i] == days[j])
                        {
                            Console.WriteLine("days from DB: " + j + " Inputed Days: " + i);
                            available = false;
                            break;
                        }
                    }
                }

            }
            return available;

        }

        /*--To check Meeting schedule using dateFrom and To, timeIn and Out,laboratory--*/
        public bool checkMeetingScheduleOnlyTimeAndDate(string dateFrom, string dateTo, string timeIn, string timeOut, string laboratory)
        {
            bool query1Avai = true, query2Avai = true, available = true;
            MySqlDataReader reader;
            string query1 = "SELECT * FROM `tbl_meetingschedule` WHERE (@timeIn BETWEEN timeIn AND timeOut) AND (@dateFrom BETWEEN dateFrom AND dateTo) AND computerLab = @laboratory";
            string query2 = "SELECT * FROM `tbl_meetingschedule` WHERE (@timeOut BETWEEN timeIn AND timeOut) AND (@dateTo BETWEEN dateFrom AND dateTo) AND computerLab = @laboratory";

            /*--Check Query 1--*/
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@timeIn", timeIn);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        query1Avai = false;
                    }
                    con.Close();
                }
            }
            /*--Check Query 2--*/
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query2;
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@dateTo", dateTo);
                    cmd.Parameters.AddWithValue("@laboratory", laboratory);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        query2Avai = false;
                    }
                    con.Close();
                }
            }

            if (query1Avai == true && query2Avai == true)
            {
                available = true;
            }
            else
            {
                available = false;
            }
            return available;
        }

        public string checkIfCourseCodeIsAReservationOrClassSchedule(string courseCode)
        {
            string schedType = string.Empty;
            string query = "SELECT COUNT(*) FROM tbl_classschedule WHERE courseCode=@courseCode";
            MySqlDataReader reader;
            using (con = new MySqlConnection(constr))
            {
                int count = 0;
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        count = Int32.Parse(reader.GetString("COUNT(*)"));
                    }
                    con.Close();

                    if (count > 0)
                    {
                        schedType = "class";
                    }
                    else
                    {
                        query = "SELECT COUNT(*) FROM tbl_meetingschedule WHERE unqCode=@unqCode";
                        con.Open();
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@unqCode", courseCode);
                        reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            count = Int32.Parse(reader.GetString("COUNT(*)"));
                        }
                        con.Close();
                        if (count > 0)
                        {
                            schedType = "meeting";
                        }
                    }
                }
            }
            return schedType;
        }

        #endregion

        #region Delete
        public void deleteDataAdminAccount(string idNumber)
        {
            string query = "DELETE FROM tbl_adminacc WHERE id=@id";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", idNumber);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        public void deleteDataFacultyAccount(string idNumber)
        {
            string query = "DELETE FROM tbl_facultyacc WHERE idNumber=@idNumber";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@idNumber", idNumber);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        public void deleteDataRowComputerLaboratory(string computerLabNumber)
        {
            string query = "DELETE FROM tbl_lab WHERE number=@number";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@number", computerLabNumber);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        public void deleteDataRowRegisteredUnit(string unitMacAddress)
        {
            string query = "DELETE FROM tbl_unitregister WHERE macAddress=@macAddress";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", unitMacAddress);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        public void deleteDataRowClassSchedule(string courseCode)
        {
            string query = "DELETE FROM tbl_classschedule WHERE courseCode=@courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        public void deleteDataRowMeetingSchedule(string unqCode)
        {
            string query = "DELETE FROM tbl_meetingschedule WHERE unqCode=@unqCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", unqCode);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        #endregion

        #region search

        public DataTable searchAllCellsInAdminAccount(string search)
        {
            DataTable dt = new DataTable();
            string query = "SELECT username as 'Username',name as 'Name',id as 'ID Number' FROM tbl_adminacc " +
                "WHERE username LIKE '%" + search + "%' OR name LIKE '%" + search + "%' " +
                "OR id LIKE '%" + search + "%'";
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
        public DataTable searchAllCellsInClassSchedule(string search)
        {
            string query = "SELECT courseCode as 'Course Code',subjectTitle as 'Subject Title',facultyidNum as 'Faculty ID',computerLab as 'Computer Laboratory',daysched as 'Day Sched',timeIn as 'Time In',timeOut as 'Time Out',dateFrom as 'From',dateTo as 'To' " +
                "FROM tbl_classschedule WHERE facultyidnum LIKE '%" + search + "%'" +
                " OR subjectTitle LIKE '%" + search + "%' OR courseCode LIKE'%" + search + "%'" +
                " OR computerLab LIKE '%" + search + "%' OR daySched LIKE '%" + search + "%' " +
                " OR timeIn LIKE '%" + search + "%' OR timeOut LIKE '%" + search + "%'" +
                " OR dateFrom LIKE '%" + search + "%' OR dateTo LIKE '%" + search + "%' ";
            //string query = "SELECT * FROM tbl_classschedule WHERE facultyidnum LIKE '%"+ search + "%'";
            DataTable dt = new DataTable();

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
        public DataTable searchAllCellsInMeetingSchedule(string search)
        {
            string query = "SELECT unqCode as 'Code',course as 'Subject',colDept as 'Department',timeIn as 'Time In',timeOut as 'Time Out' ,dateFrom as 'Date From',dateTo as 'Date To',name as 'Faculty Name'" +
                " FROM tbl_meetingschedule WHERE name LIKE '%" + search + "%'" +
                " OR dateFrom LIKE '%" + search + "%' OR dateTo LIKE '%" + search + "%'" +
                " OR timeIn LIKE '%" + search + "%' OR timeOut LIKE '%" + search + "%'" +
                " OR course LIKE '%" + search + "%' OR colDept LIKE '%" + search + "%'" +
                " OR laboratory LIKE '%" + search + "%'";
            //string query = "SELECT * tbl_meetingschedule WHERE name LIKE '%" + search + "%'";
            DataTable dt = new DataTable();

            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    //da.SelectCommand.Parameters.AddWithValue("@search", search);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }
        public DataTable searchAllCellsInFacultyAccount(string search)
        {
            string query = "SELECT idNumber as 'ID Number',name as 'Name',position as 'Position',department as 'Department' FROM tbl_facultyacc " +
                "WHERE idNumber LIKE '%" + search + "%' OR name LIKE '%" + search + "%' OR position LIKE '%" + search + "%' OR department LIKE '%" + search + "%'";

            DataTable dt = new DataTable();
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

        public DataTable searchReportsAttendanceAndWorkstation(string searchCourseCode, string date, string time, string Filter)
        {
            DataTable dt = new DataTable();
            string queryAttendance, queryWorkstation;
            queryAttendance = "SELECT datelog,courseCode,computerLabName,name,timeLog,action " +
                    "FROM tbl_workstationLog WHERE courseCode LIKE '%" + searchCourseCode + "%' AND dateLog LIKE '%" + date + "%' AND timeLog LIKE '%" + time + "%' AND (action='login' OR action='logout') " +
                    "GROUP BY dateLog,name,action";
            queryWorkstation = "SELECT stationName,computerLabName,dateLog,timeLog,idnumber,name FROM tbl_workstationlog " +
                "WHERE courseCode LIKE '%" + searchCourseCode + "%' AND dateLog LIKE '%" + date + "%' AND timeLog LIKE '%" + time + "%' GROUP BY dateLog,idnumber";

            if (Filter == "Attendance")
            {
                using (con = new MySqlConnection(constr))
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(queryAttendance, con))
                    {
                        con.Open();
                        da.Fill(dt);
                        con.Close();
                    }
                }
            }
            else
            {
                using (con = new MySqlConnection(constr))
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(queryWorkstation, con))
                    {
                        con.Open();
                        da.Fill(dt);
                        con.Close();
                    }
                }
            }
            return dt;
        }
        #endregion

        #region update
        public void updateOverrideScrnlockCode(string newCode)
        {
            bool tblNull = false;
            using (con = new MySqlConnection(constr))
            {
                string query1 = "SELECT COUNT(*) FROM tbl_override";
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;



                    int num = int.Parse(cmd.ExecuteScalar().ToString());
                    if (num == 0)
                    {
                        tblNull = true;
                    }
                    con.Close();


                }
            }
            string query;
            if (tblNull == true)
            {
                query = "INSERT INTO tbl_override(Code) VALUES(@newCode)";

            }
            else
            {
                query = "UPDATE tbl_override SET Code = @newCode";
            }

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@newCode", newCode);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        public void updateComLabScreenLock(string comLab, string Active)
        {
            string query = "UPDATE tbl_lab SET ScreenActive = @active WHERE name = @comLab";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@active", Active);
                    cmd.Parameters.AddWithValue("@comLab", comLab);

                    cmd.ExecuteNonQuery();
                    con.Close();


                }
            }
        }
        public bool updateAdminAccount(string name, string id, string newPassword, string oldPassword, string username, string primaryId)
        {
            bool success = false;
            bool checkAccount = false;
            string query1 = "SELECT * FROM tbl_adminacc WHERE id=@id AND password=@oldPassword";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@oldPassword", oldPassword);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        checkAccount = true;
                    }

                    con.Close();
                }
            }

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                if (checkAccount == true)
                {
                    string query2 = "UPDATE tbl_adminacc SET username = @username WHERE unqCode = @unqCode";
                    using (con = new MySqlConnection(constr))
                    {
                        using (MySqlCommand cmd = con.CreateCommand())
                        {
                            con.Open();
                            cmd.CommandText = query2;
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@unqCode", primaryId);
                            cmd.ExecuteNonQuery();
                            con.Close();
                            success = true;

                        }
                    }
                }
                else
                {

                    MessageBox.Show("Old Password Does not match", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                if (checkAccount == true)
                {
                    string query2 = "UPDATE tbl_adminacc SET name = @name, id = @id, username = @username, password = @password WHERE unqCode = @unqCode";
                    using (con = new MySqlConnection(constr))
                    {
                        using (MySqlCommand cmd = con.CreateCommand())
                        {
                            con.Open();
                            cmd.CommandText = query2;
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@password", newPassword);
                            cmd.Parameters.AddWithValue("@unqCode", primaryId);
                            cmd.ExecuteNonQuery();
                            con.Close();
                            success = true;

                        }
                    }
                }
                else
                {

                    MessageBox.Show("Old Password Does not match", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }



            return success;

        }

        public bool updateAdminPassword(string primaryid, string username, string EncryptedNewPass, string EncrypterCurrentPass)
        {
            bool found = false;

            string query1 = "SELECT * FROM tbl_adminacc WHERE username=@username AND password=@password";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query1;
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", EncrypterCurrentPass);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        found = true;
                    }
                    con.Close();
                }
            }

            if (found == true)
            {
                string query = "UPDATE tbl_adminacc SET password=@Newpass WHERE unqCode=@unqCode AND username=@username";

                using (con = new MySqlConnection(constr))
                {
                    using (MySqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@Newpass", EncryptedNewPass);
                        cmd.Parameters.AddWithValue("@unqCode", primaryid);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@CurrentPass", EncrypterCurrentPass);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Incorrect Current Password", "Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            return found;

        }

        public bool updateAdminPersonlInfo(string primaryid, string username, string id, string name, string Encryptedpassword)
        {
            bool found = false;
            string query = "SELECT * FROM tbl_adminacc WHERE unqCode=@primaryid AND password=@password";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@primaryid", primaryid);
                    cmd.Parameters.AddWithValue("@password", Encryptedpassword);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        found = true;
                    }
                    con.Close();
                }
            }

            if (found == true)
            {
                query = "UPDATE tbl_adminacc SET username=@username,name=@name,id=@id WHERE unqCode=@primarykey";
                using (con = new MySqlConnection(constr))
                {
                    using (MySqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();
                        cmd.CommandText = query;
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@primarykey", primaryid);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return found;
        }
        #endregion

        #region backup and restore
        public void backupDatabase(string fileDirectory)
        {
            using (MySqlConnection con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    using (MySqlBackup mb = new MySqlBackup(cmd))
                    {
                        cmd.Connection = con;
                        con.Open();
                        mb.ExportToFile(fileDirectory);
                        con.Close();
                        //MessageBox.Show("MYSQL: Backup Success!");
                    }
                }
            }
        }

        public void ImportDatabase(string fileNameAndDirectory, string database, string connectionWODb)
        {
            //Testing Restore
            //string constrTest = "server=localhost;port=3306;username = root;password=";


            //DATABASE DOES NOT EXIST CREATE
            using (MySqlConnection con = new MySqlConnection(connectionWODb))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = "CREATE DATABASE IF NOT EXISTS `" + database + "`";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Database Created");
                    con.Close();

                }


            }

            string connectionWDb = connectionWODb + ";database=" + database;
            //string fileNameAndDirectory = openfile.FileName;
            MessageBox.Show(fileNameAndDirectory);
            using (MySqlConnection con = new MySqlConnection(connectionWDb))
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    using (MySqlBackup mb = new MySqlBackup(cmd))
                    {
                        cmd.Connection = con;
                        con.Open();
                        mb.ImportFromFile(fileNameAndDirectory);
                        con.Close();
                        MessageBox.Show("Database Imported");
                    }
                }
            }
        }
        #endregion

        #region report
        public DataTable GenReportAttendance(string courseCode, string dateFrom, string dateTo)
        {
            DataTable dt = new DataTable();
            string query = "select a.name,a.courseCode,a.dateLog,Time_Format(a.timeLog, '%r') as 'Time-In', Time_Format(b.timeLog, '%r') as 'Time-Out' " +
                "from tbl_workstationlog a INNER JOIN tbl_workstationlog b on a.courseCode = b.courseCode " +
                "where a.action = 'login' and b.action = 'logout' AND a.courseCode = @courseCode " +
                "AND (a.dateLog BETWEEN @dateFrom And @dateTo)" +
                "GROUP BY dateLog,name";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                    da.SelectCommand.Parameters.AddWithValue("@dateFrom",dateFrom);
                    da.SelectCommand.Parameters.AddWithValue("@dateTo", dateTo);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }

        public DataTable GenReportWorkstation(string courseCode, string dateFrom, string dateTo)
        {
            DataTable dt = new DataTable();
            string query = "SELECT dateLog as 'Date Log',computerLabName as 'Unit',name as 'Name' FROM tbl_workstationLog " +
                "WHERE courseCode= @courseCode AND (dateLog BETWEEN @dateFrom AND @dateTo) GROUP BY dateLog,idnumber";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    
                    da.SelectCommand.Parameters.AddWithValue("@courseCode",courseCode);
                    da.SelectCommand.Parameters.AddWithValue("@dateFrom", dateFrom);
                    da.SelectCommand.Parameters.AddWithValue("@dateTo", dateTo);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }
        #endregion


        /*On Test*/
        /*Query to split the login and logut Action in the mysql*/
        //select a.courseCode, a.dateLog, a.timeLog, a.action, b.timeLog, b.action from tbl_workstationlog a inner join tbl_workstationlog b on a.courseCode = b.courseCode where a.action= 'login' and b.action= 'logout' AND a.courseCode = '8990'
        public DataTable reportAttendance(string searchCourseCode, string date, string time)
        {
            DataTable dt = new DataTable();
            string query = "select a.name,a.courseCode,a.dateLog,TIME_FORMAT(a.timeLog, '%r') as 'Time-In', " +
                "TIME_FORMAT(b.timeLog, '%r') as 'Time-Out'" +
                " from tbl_workstationlog a inner join tbl_workstationlog b on a.courseCode = b.courseCode " +
                "where a.action = 'login' and b.action = 'logout' " +
                "AND a.courseCode LIKE '%" + searchCourseCode + "%' AND a.dateLog LIKE '%" + date + "%' AND a.timeLog LIKE '%" + time + "%' " +
                "GROUP BY dateLog,name";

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

        public DataTable reportWorkstation(string searchCourseCode, string date, string time)
        {
            DataTable dt = new DataTable();
            string query = "SELECT stationName,computerLabName,dateLog,timeLog,idnumber,name FROM tbl_workstationlog " +
                "WHERE courseCode LIKE '%" + searchCourseCode + "%' AND dateLog LIKE '%" + date + "%' AND timeLog LIKE '%" + time + "%' GROUP BY dateLog,idnumber";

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
        /*Check If The RFID is Admin*/
        public bool checkAdminRFID(string rfidCode)
        {
            bool exist = false;
            string query = "SELECT COUNT(*) FROM `tbl_facultyacc` WHERE position = 'ADMIN' AND rfidCode= @courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", rfidCode);
                    int i = Convert.ToInt32(cmd.ExecuteScalar().ToString());

                    if (i > 0)
                    {
                        exist = true;
                    }
                }

            }
            return exist;
        }

        /*Update Faculty Account into Deactivate*/
        public void updateFacultyAccountActive(string id, bool Active)
        {
            string query = "UPDATE tbl_facultyacc SET Active = @active WHERE idNumber=@id ";


            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@active", Active);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        public DataTable sampleContain()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * from tbl_workstationlog";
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
        /*End On Test*/



    }
}

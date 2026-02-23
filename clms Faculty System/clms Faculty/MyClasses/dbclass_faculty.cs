using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace clms_Faculty.MyClasses
{
    class dbclass_faculty
    {
        //string constr = "server=192.168.131.139;port=3306;username=cap2;password=;database=db_capsv2";
        //string constr = "server=localhost;port=3306;username=root;password=;database=db_capsv2";
        string constr = Program.defconstr;
        MySqlConnection con;
        MySqlDataReader reader;
        MySqlCommand cmd;

        #region DB Methods

        #region display
        public DataTable displayStudentClass(string courseCode)
        {
            DataTable dt = new DataTable();
            string query = "SELECT id as 'ID Number',name as 'Student Name' FROM tbl_studentschedule WHERE courseCode=@courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                    da.Fill(dt);
                    con.Close();
                }
            }

            return dt;
        }

        public DataTable displayAllLabName()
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
        public DataTable displayStudentAttendance(string courseCode)
        {
            DataTable dt = new DataTable();
            string query = "SELECT stationName as 'Unit',idNumber as 'ID Number' FROM tbl_workstationlog WHERE courseCode=@courseCode GROUP BY idnumber";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }

        #endregion

        #region return
        public string returnTimeInLog(string currentDate, string courseCode)
        {
            string retVal = string.Empty;
            string query = "SELECT timeLog FROM tbl_workstationlog WHERE courseCode = @courseCode AND dateLog = @currentDate GROUP by dateLog";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    MySqlDataReader reader;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        retVal = reader.GetString("timeLog");
                    }
                    reader.Close();
                }
            }
            return retVal;
        }
        public string returnDaySchedule(string courseCode)
        {
            string retVal = string.Empty;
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
                        retVal = reader.GetString("daySched");
                    }
                    reader.Close();
                }
            }
            return retVal;
        }
        public string returnFacultyName(string rfid)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_facultyacc WHERE rfidCode=@rfidCode";
            using (con = new MySqlConnection(constr))
            {

                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@rfidCode", rfid);

                    MySqlDataReader dr;
                    dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        retVal = dr.GetString("name");
                    }
                    dr.Close();
                }

            }
            return retVal;
        }
        public string returnFacultyIdNumber(string rfid)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_facultyacc WHERE rfidCode = @rfidCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@rfidCode", rfid);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        retVal = reader.GetString("idNumber");
                    }
                    reader.Close();

                }
            }
            return retVal;
        }
        public string returnSubjectName(string courseCode)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        retVal = reader.GetString("subjectTitle");
                    }
                }
            }
            return retVal;
        }


        public string returnComputerlab(string courseCode)
        {
            string retVal = string.Empty;

            string query = "SELECT * FROM tbl_classschedule WHERE courseCode=@courseCode";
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
                        retVal = reader.GetString("computerLab");
                    }
                    reader.Close();
                }
            }
            return retVal;
        }//Return Computer Lab based on course code

        public DateTime returnScheduleDateFrom(string courseCode)
        {
            string retval = string.Empty;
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
                        retval = reader.GetString("dateFrom");
                    }
                    reader.Close();
                }
                return DateTime.Parse(retval);
            }
        }

        public DateTime returnScheduleDateTo(string courseCode)
        {
            string retval = string.Empty;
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
                        retval = reader.GetString("dateTo");
                    }
                    reader.Close();
                }
                return DateTime.Parse(retval);
            }
        }

        public string returnScheduleTimeIn(string courseCode)
        {
            string retval = string.Empty;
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
                        retval = reader.GetString("timeIn");
                    }
                    reader.Close();
                }
                return retval;
            }
        }

        public string returnScheduleTimeOut(string courseCode)
        {
            string retval = string.Empty;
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
                        retval = reader.GetString("timeOut");
                    }
                    reader.Close();
                }
                return retval;
            }
        }

        public string returnUnitLabName(string macAddress)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress = @macAddress";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;

                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        retVal = reader.GetString("labNumber");
                    }

                    reader.Close();
                }
            }
            return retVal;
        }

        public string returnUnitPCName(string macAddress)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress = @macAddress";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;

                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@macAddress", macAddress);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        retVal = reader.GetString("pcName");
                    }

                    reader.Close();
                }
            }
            return retVal;
        }

        public string returnTotalNumberOfStudents(string courseCode)
        {
            string value = string.Empty;
            string query = "SELECT COUNT(*) FROM tbl_studentschedule WHERE courseCode=@courseCode";
            //string query = "SELECT COUNT(*) FROM tbl_studentschedule JOIN tbl_classschedule " +
            //    "ON tbl_studentschedule.courseCode=tbl_classschedule.courseCode " +
            //    "WHERE (tbl_studentschedule.courseCode = @courseCode AND tbl_classschedule.sem = '1st')";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    MySqlDataReader reader;
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        value = reader.GetString("COUNT(*)");
                    }
                    con.Close();
                }
            }
            return value;
        }
        #endregion


        #region check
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
        public bool checkOverrideCode(string code)
        {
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
                    while (reader.Read())
                    {
                        availble = true;
                    }
                    con.Close();
                }
            }
            return availble;
        }
        public bool checkOverrideCodeNull()
        {
            bool NumNull = false;

            string query = "SELECT COUNT(*) FROM `tbl_override`";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    int num = int.Parse(cmd.ExecuteScalar().ToString());
                    if (num == 0)
                    {
                        NumNull = true;
                    };
                }
            }
            return NumNull;
        }

        public bool checkConnection(string connectionString)
        {
            bool result = false;
            try
            {
                using (con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    con.Close();
                    result = true;
                }
            }
            catch
            {
                result = false;
            }
            return result;
        }
        public string checkfacultySched(string currentDate, string facultyID, string currentTime, string comLabNumber)
        {
            //bool exist = false;
            string retCode = string.Empty;
            string query = "SELECT * FROM tbl_classschedule WHERE (@currentDate BETWEEN dateFrom AND dateTo) AND (@currentTime BETWEEN timeIn AND timeOut) AND facultyidnum=@facultyID AND computerLab=@computerLab";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.Parameters.AddWithValue("@facultyID", facultyID);
                    cmd.Parameters.AddWithValue("@currentTime", currentTime);
                    cmd.Parameters.AddWithValue("@computerLab", comLabNumber);

                    MySqlDataReader reader;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        //exist = true;
                        retCode = reader.GetString("courseCode");
                    }
                    reader.Close();
                }
                return retCode;
            }

        }
        public bool checkIfThisUnitAlreadyRegisterd(string macAddress)
        {
            bool retVal = false;
            string query = "SELECT * FROM tbl_unitregister WHERE macAddress = @macAddress";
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
                        retVal = true;
                    }
                    reader.Close();
                }
            }
            return retVal;

        }

        public bool checkIfMeetingScheduleExist(string Code, string name, string currentDate, string currentTime)
        {
            bool exist = false;
            string query = "SELECT COUNT(*) FROM tbl_meetingschedule WHERE unqCode=@unqCode AND name=@name AND (@curdate BETWEEN dateFrom AND dateTo) AND (@curtime BETWEEN timeIn AND timeOut)";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@unqCode", Code);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@curdate", currentDate);
                    cmd.Parameters.AddWithValue("@curtime", currentTime);
                    MySqlDataReader reader;
                    reader = cmd.ExecuteReader();
                    int countFound = 0;
                    while (reader.Read())
                    {
                        countFound = Int32.Parse(reader.GetString("COUNT(*)"));
                        if (countFound == 0)
                        {
                            exist = false;
                        }
                        else
                        {
                            exist = true;
                        }

                    }
                    reader.Close();
                }
            }
            return exist;
        }
        #endregion

        #region register

        public void registerStudentSched(string id, string name, string facultyId, string courseCode, string labNumber, string timein, string timeout, string dateFrom, string dateTo)
        {
            string query = "INSERT INTO tbl_studentschedule(id,name,facultyId,courseCode,laboratory,timeIn,timeOut,dateFrom,dateTo)" +
                " VALUES(@id,@name,@facultyId,@courseCode,@laboratory,@timeIn,@timeOut,@dateFrom,@dateTo)";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@facultyId", facultyId);
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@laboratory", labNumber);
                    cmd.Parameters.AddWithValue("@timeIn", timein);
                    cmd.Parameters.AddWithValue("@timeOut", timeout);
                    cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
                    cmd.Parameters.AddWithValue("@dateTo", dateTo);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        //Register Faculty Unit
        public void registerUnit(string macAddress, string labNumber, string pcName)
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

        public void logOutForTotalHoursOfClass(string courseCode, string date, string totalHours, string type)
        {
            string query = "INSERT INTO tbl_totalHours(courseCode,date,totalHours,type) VALUES(@courseCode,@date,@totalHours,@type)";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@totalHours", totalHours);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        #endregion

        #region search
        public DataTable searchAllCellsClassList(string search, string courseCode)
        {
            string query = "SELECT id as 'ID Number',name as 'Student Name' FROM tbl_studentschedule WHERE courseCode=@courseCode AND" +
                " id LIKE %@search% AND name LIKE %@search% ";
            DataTable dt = new DataTable();
            using (con = new MySqlConnection(constr))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    con.Open();
                    da.SelectCommand.Parameters.AddWithValue("@courseCode", courseCode);
                    da.SelectCommand.Parameters.AddWithValue("@search", courseCode);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }
        #endregion

        #region delete
        public void deleteStudent(string id, string coursecode)
        {
            //string query = "INSERT INTO tbl_studentschedule(id,name,facultyId,courseCode,laboratory,timeIn,timeOut,dateFrom,dateTo)" +
            //       " VALUES(@id,@name,@facultyId,@courseCode,@laboratory,@timeIn,@timeOut,@dateFrom,@dateTo)";

            string query = "DELETE FROM tbl_studentschedule WHERE id=@id AND courseCode=@courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@courseCode", coursecode);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        #endregion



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

        public bool checkClassSchedSubstitute(string currentDate, string currentTime, string comLabNumber, string coursecode)
        {
            bool scheduled = false;
            string retCode = string.Empty;
            string query = "SELECT * FROM tbl_classschedule WHERE (@currentDate BETWEEN dateFrom AND dateTo) AND (@currentTime BETWEEN timeIn AND timeOut) AND computerLab=@computerLab AND courseCode=@courseCode";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@currentDate", currentDate);
                    cmd.Parameters.AddWithValue("@currentTime", currentTime);
                    cmd.Parameters.AddWithValue("@computerLab", comLabNumber);
                    cmd.Parameters.AddWithValue("@courseCode", coursecode);
                    MySqlDataReader reader;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        scheduled = true;

                    }
                    reader.Close();
                }
                return scheduled;
            }

        }

        /*On Test*/
        /*timeTable value only 'timeIn','timeOut','dateFrom',or 'dateTo'*/
        public string returnClassDateTimeComlumn(string courseCode, string comLab, string tableName, string columnName, string columnNameCode)
        {
            string retVal = string.Empty;
            string query = "SELECT * FROM " + tableName + " WHERE " + columnNameCode + "=@courseCode " +
                "AND computerLab=@comLab";
            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@courseCode", courseCode);
                    cmd.Parameters.AddWithValue("@comLab", comLab);
                    MySqlDataReader reader;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        retVal = reader.GetString(columnName);
                    }
                    reader.Close();
                }
            }
            return retVal;
        }


        /*End On Test*/

        public Boolean checkRegisterdedStudent(string rfidCode)
        {
            //Check database table "tbl_registeredStudent"
            bool result = false;
            var sql = "SELECT COUNT(*) FROM tbl_registerdstudent WHERE codr = @rfidCode";

            using (con = new MySqlConnection(constr))
            {
                using (MySqlCommand cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@rfidCode", rfidCode);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        result = true;
                    }
                    con.Close();
                }
            }
            return result;
        }

        public Boolean checkRegistedProfessor(string rfidCode)
        {
            bool result = false;
            var sql = "SELECT COUNT(*) FROM tbl_facultyacc WHERE rfidCode = @rfidCode";
            using(con = new MySqlConnection(constr))
            {
                using(cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@rfidCode", rfidCode);
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        result = true;
                    }
                    con.Close();
                }
            }
            return result;
        }

        public Boolean checkStudentSchedule(string id, string laboratory, string currentTime, string currentDate)
        {
            bool result = false;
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
                        result = true;
                    }
                    reader.Close();
                }
            }

            return result;

        }

        public string returnStudentID(string rfidCode) {
            string result = string.Empty;
            var sql = "SELECT idNumber FROM tbl_registerdstudent WHERE code = @rfidCode";
            using(con = new MySqlConnection(constr))
            {
                using(cmd = con.CreateCommand())
                {
                    con.Open();
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@rfidCode", rfidCode);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        result = reader.GetString("idNumber");
                    }
                    con.Close();
                }
            }
            return result;
        }

        public Boolean checkTheProffesorLog(string courseCode, string action)
        {
            bool result = false;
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
                        result = true;
                    }
                }
            }
            return result;
        }

        public string returnCourseCode(string id, string laboratory, string currentTime, string currentDate)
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

        public void registerDataPreLog(string idNumber,string unit,string laboratory,string timeLog,string dateLog)
        {
            var sql = "INSERT INTO pre_log(idNumber,unit,laboratory,timeLog,dateLog) VALUES(@idNumber,@unit,@laboratory,@timeLog,@dateLog)";
            using(con = new MySqlConnection(constr))
            {
                con.CreateCommand();
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@idNumber", idNumber);
                cmd.Parameters.AddWithValue("@unit", unit);
                cmd.Parameters.AddWithValue("@laboratory", laboratory);
                cmd.Parameters.AddWithValue("@timeLog", timeLog);
                cmd.Parameters.AddWithValue("@dateLog", dateLog);
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }

       
    }

   
    #endregion

}


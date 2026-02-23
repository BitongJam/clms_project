using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clms_Faculty.MyClasses;
using MySql.Data.Types;

namespace clms_Faculty.MyClasses
{
    class ArduinoRFID
    {
        public string Readdata_Ifitisexist()
        {
            string rfid = string.Empty;
            
            try
            {
                SerialPort myport = new SerialPort();
                myport.BaudRate = 9600;
                myport.PortName = "COM6";
                myport.Open();
                

              
                    string data_read = myport.ReadLine().Trim();

                    /*  if(data_read == "87 8f 2f 63")
                      {
                          MessageBox.Show("access granted");
                      }
                      else
                      {
                          MessageBox.Show("access denied");
                      }

                      MessageBox.Show("data: "+data_read);*/
                    //
                    //if(new dbclass_faculty().SELECT_screenlockcheckifexist(data_read))
                    //{
                    //    msg = true;
                    //    new Form_main().label_idnumber.Text = "pass";
                    //    // new Form_main().label_name.Text = new Mysql_class().SELECT_getdata_id(data_read);
                    //    MessageBox.Show(new Form_main().label_idnumber.Text = new dbclass_faculty().SELECT_getdata_id(data_read));

                    //}
                    //else
                    //{
                    //    msg = false;
                    //}
                    //string datafromrfid = data_read;
                    //MessageBox.Show(data_read);
                    // msg = data_read;
                    
                    rfid = data_read;

                    
                    myport.Close();
                    

                

               
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                
            }
            return rfid;

        }

       

      
    }
}

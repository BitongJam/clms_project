using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clms_v1_05_03_20.MyClass
{
    class ArduinoRFID
    {
        public String Readdata()
        {
            string msg = "";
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
                        //string datafromrfid = data_read;
                        //MessageBox.Show(data_read);
                        msg = data_read;

                        myport.Close();

                    
                

            }
            catch (Exception x)
            {
                
                MessageBox.Show(x.Message);
                
            }
            return msg;

        }

        
    }
}

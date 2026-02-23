using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace clms_v1_05_03_20.MyClass
{
    public class EncryptData
    {
        public static string Encypted(string data) {
            
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                UTF8Encoding utf8 = new UTF8Encoding();
                byte[] dataByte = md5.ComputeHash(utf8.GetBytes(data));
                return Convert.ToBase64String(dataByte);
            }
           
        }
    }
}

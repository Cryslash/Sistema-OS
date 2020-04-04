using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Management;

namespace Interface_UI
{

    [System.Serializable]
    
    public class XML_DB_Info
    {           
         public string Server { get; set; }
         public string User { get; set; }
         public string Pass { get; set; }
         public void Save(string filename)
         {
             using (var stream = new FileStream(filename, FileMode.Create))
             {
                 var xml = new XmlSerializer(typeof(XML_DB_Info));
                 xml.Serialize(stream, this);
             }
         }
         public static XML_DB_Info LoadFromFile(string filename)
         {
             using (var stream = new FileStream(filename, FileMode.Open))
             {
                 var xml = new XmlSerializer(typeof(XML_DB_Info));
                 return (XML_DB_Info)xml.Deserialize(stream);
             }
         }        
    }

    public class Cryptography
    {
        Byte[] IV = new byte[] { 0x0012, 0x0034, 0x0056, 0x0078, 0x0090, 0x00AB, 0x00CD, 0x00EF, 0x0013, 0x0045, 0x0099, 0x0AA, 0x0012, 0x0056, 0x0012, 0x0009 };
        Byte[] key = System.Text.Encoding.UTF8.GetBytes("@A#b$C%d");

        public string Encrypt(string strValor)
        {
            try
            {
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                Byte[] inputByteArray = System.Text.Encoding.UTF8.GetBytes(strValor);
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        public string Decrypt(string StrValor)
        {
            Byte[] inputByteArray = new byte[StrValor.Length];
            try
            {
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(StrValor);
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

       /* public static async Task<string> ReturnHardwareID()
        {
            try
            {
                byte[] Bytes;
                byte[] HashedBytes;
                StringBuilder sb = new StringBuilder();

                Task task = Task.Run(()) =>
                {
                  Management
                });
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }*/
    }
}

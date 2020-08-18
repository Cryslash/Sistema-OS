using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.Xml.Linq;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Management;
using System.Net;
using System.Net.Mail;
using Microsoft.Reporting.WinForms;
using System.Windows.Forms;

namespace Interface_UI
{

    [System.Serializable]
    
    public class XML_DB_Info
    {           
         public string Server { get; set; }
         public string User { get; set; }
         public string Pass { get; set; }
         public string Version { get; set; }
         public string Date { get; set; }
         public string NewVersion { get; set; }
         public string LogoPath { get; set; }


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
        public static void EditVersion(string s)
        {
            string val = XML_DB_Info.LoadFromFile("cfg.xml").Version;
            XDocument xmlDoc = XDocument.Load("cfg.xml");
            foreach (var item in (from item in xmlDoc.Descendants("XML_DB_Info")
                                  where item.Element("Version").Value == val
                                  select item).ToList())
            {
                item.Element("Version").Value = s;
                item.Element("Date").Value = DateTime.Now.ToString("dd/MM/yyyy H:mm");
            }
            xmlDoc.Save("cfg.xml");
        }       
        public static void EditNewVersion(string s)
        {
            string val = XML_DB_Info.LoadFromFile("cfg.xml").NewVersion;
            XDocument xmlDoc = XDocument.Load("cfg.xml");
            foreach (var item in (from item in xmlDoc.Descendants("XML_DB_Info")
                                  where item.Element("NewVersion").Value == val
                                  select item).ToList())
            {
                item.Element("NewVersion").Value = s;
            }
            xmlDoc.Save("cfg.xml");
        }
        public static void EditLogoPath(string path)
        {
            string val = XML_DB_Info.LoadFromFile("cfg.xml").LogoPath;
            XDocument xmlDoc = XDocument.Load("cfg.xml");
            foreach (var item in (from item in xmlDoc.Descendants("XML_DB_Info")
                                  where item.Element("LogoPath").Value == val
                                  select item).ToList())
            {
                item.Element("LogoPath").Value = path;
            }
            xmlDoc.Save("cfg.xml");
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

        public string SerialKeyDecrypt(string StrValor)
        {
            Byte[] key = System.Text.Encoding.UTF8.GetBytes("p@$$W0rD");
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
            catch
            {
                //throw erro;
                string message = "A chave informada não é válida.";
                return message;
            }
        }
    }

    class HardwareID
    {
        public static string Get_HardwareId => ReturnHardwareID().Result;
        private static async Task<string> ReturnHardwareID()
        {
            try
            {
                byte[] bytes;
                byte[] hashedBytes;
                StringBuilder sb = new StringBuilder();

                Task task = Task.Run(() =>
                {
                    ManagementObjectSearcher cpu = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                    ManagementObjectCollection cpu_collection = cpu.Get();
                    foreach (ManagementObject obj in cpu_collection)
                    {
                        sb.Append(obj["ProcessorId"].ToString().Substring(0, 4));
                        break;
                    }

                    ManagementObjectSearcher bios = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
                    ManagementObjectCollection bios_collection = bios.Get();
                    foreach (ManagementObject obj in bios_collection)
                    {
                        sb.Append(obj["Version"].ToString().Substring(0, 4));
                        break;
                    }

                    ManagementObjectSearcher hdd = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
                    ManagementObjectCollection hdd_collection = hdd.Get();
                    foreach (ManagementObject obj in hdd_collection)
                    {
                        sb.Append(obj["SerialNumber"].ToString().Substring(0, 4));
                        break;
                    }
                });
                Task.WaitAll(task);
                bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
                hashedBytes = System.Security.Cryptography.SHA256.Create().ComputeHash(bytes);
                return await Task.FromResult(Convert.ToBase64String(hashedBytes).Substring(25));
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
    }
    public class Mail
    {
        public void sendMail(ReportViewer reportViewer, string email)
        {
            SmtpClient client = new SmtpClient();
            NetworkCredential credential = new NetworkCredential();

            //configurações do client
            client.Host = "smtp.gmail.com";
            client.Port = 587;
            client.EnableSsl = true;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;

            //credenciais de acesso ao email
            Cryptography cry = new Cryptography();
            Cfg_BLL cfg = new Cfg_BLL();
            string[] s = new string[4];
            s = cfg.Buscar_Conta_EmailDAL();
            credential.UserName = s[0];
            credential.Password = cry.Decrypt(s[1]);

            //definir as credenciais do client
            client.Credentials = credential;

            //preparar a mensagem para enviar
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress(s[0]);
            msg.Subject = s[2];
            msg.IsBodyHtml = true;
            msg.Body = s[3];
            msg.To.Add(email);

            //preparando o anexo
            Warning[] warnings;
            string[] streamids;
            string mimeType;
            string encoding;
            string extension;

            byte[] bytes = reportViewer.LocalReport.Render
            ("pdf", null, out mimeType, out encoding, out extension, out
            streamids, out warnings);

            MemoryStream memoryStream = new MemoryStream(bytes);
            memoryStream.Seek(0, SeekOrigin.Begin);
                        
            Attachment attachment = new Attachment(memoryStream, "Orçamento.pdf");
            msg.Attachments.Add(attachment);

            //enviando o email
            client.Send(msg);

            memoryStream.Close();
            memoryStream.Dispose();
        }
    }

    public class SerialKey
    {
        public bool Validator()
        {
            Cfg_BLL cfg = new Cfg_BLL();
            Cryptography cry = new Cryptography();

            if (cfg.Ler_PeriodoDAL() != string.Empty)
            {
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    return true;
                }
                else if ((cfg.Ler_RegistroDAL() != "" && Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <= Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL()))
                    && cfg.Ler_Data_AtivacaoDAL() < DateTime.Now))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;                
                //montarNot("Registro", "Verificamos que você não \npossui uma chave de licença\nválida. Contate o suporte\npara adquiri-la.");
            }
        }

        public void block()
        {
            Form F = null;
            foreach (Form f in Application.OpenForms.OfType<fPrincipal>())
            {
                if (f.Name == "fPrincipal")
                {
                    F = f;
                }
            }

            if (F != null)
            {
                foreach (Panel p in F.Controls.OfType<Panel>())
                {
                    if (p.Name == "pLeftBar")
                    {
                        foreach (Button b in p.Controls.OfType<Button>())
                        {
                            if (b.Name != "btnSobre")
                                b.Enabled = false;
                        }
                    }
                    if (p.Name == "pTopButtons")
                    {
                        foreach (Button b in p.Controls.OfType<Button>())
                        {
                            if (b.Name == "btnConfig")
                                b.PerformClick();
                        }
                    }
                }
            }
        }
    }
}

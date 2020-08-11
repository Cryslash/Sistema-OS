using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Xml.Serialization;
using System.Xml.Linq;
using System.IO;

namespace Updater.Data
{     
        public class XML_DB_Info
        {                     
            public string NewVersion { get; set; }         
                        
            public static XML_DB_Info LoadFromFile(string filename)
            {
                using (var stream = new FileStream(filename, FileMode.Open))
                {
                    var xml = new XmlSerializer(typeof(XML_DB_Info));
                    return (XML_DB_Info)xml.Deserialize(stream);
                }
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
        }
    
}
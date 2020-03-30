using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.ComponentModel;
using System.IO;
using Updater.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;
using System.Reflection;
using System.Windows.Forms;
using Updater.UI;

namespace Updater
{
    public class Updater : Component
    {
        private const String LocalUpdateFile = @".\UpdateInfo.dat";        

        public String UpdateUrl { get; set; }
        SplashScreen SP = null;
        
        public void SplashScreen()
        {
            SP = new SplashScreen();
            Application.Run(SP);            
        }

        public bool ServerCheck(string s)
        {
            WebRequest request = WebRequest.Create(s);
            Thread t = new Thread(new ThreadStart(SplashScreen));            
            try
            {
                t.Start();
                Thread.Sleep(5000);
                //Envia a requisição e recebe uma resposta ,  não recebendo é lançada uma exceção e o código segue pro catch
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                //Testa se o status code da resposta foi 200 ,  que é retornado quando a url está online .
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return true;                    
                }
                else
                {
                    //status code diferente de OK, manda pro catch
                    throw new Exception();
                }                
            }
            catch
            {
                return false;
            }
            finally
            {
                if (Application.OpenForms.OfType<SplashScreen>().Count() == 1)                
                {
                    try
                    {
                        //wait(1000);
                        
                        t.Abort();
                    }
                    catch (ThreadAbortException )
                    {
                        Thread.ResetAbort();
                    }
                   // finally 
                   // {          
                   //     t.Abort();
                   // }
                }
            }
        }

        public void AutoUpdate()
        {            
            if (ServerCheck(UpdateUrl) == true)
            {
                try
                {
                    CleanUp();

                    WebClient downloadClient = new WebClient();
                    downloadClient.DownloadFile(UpdateUrl, LocalUpdateFile);
                    downloadClient.Dispose();

                    if (!File.Exists(LocalUpdateFile))
                        throw new FileNotFoundException("O arquivo de atualização local não foi encontrado!", LocalUpdateFile);

                    UpdateSaveFile localFile = DecodeSaveFile(LocalUpdateFile);

                    Version localVersion = Assembly.GetEntryAssembly().GetName().Version;
                    Version onlineVersion = Version.Parse(localFile.VersionString);

                    if (onlineVersion > localVersion)
                    {
                        if (MessageBox.Show(String.Format("Nova versão disponível, {0}\nDeseja instalar agora?", onlineVersion.ToString()), "Atualização", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            frmUpdater updateForm = new frmUpdater(localFile, GetPath(UpdateUrl));
                            updateForm.ShowDialog();
                        }
                        else
                        {
                            Version_DAL ver = new Version_DAL();
                            ver.Gravar_Alerta_Versao(onlineVersion.ToString());
                        }

                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("Erro checando por atualizações\ntente novamente mais tarde!\n\nErro:" + e.Message, "Atualização", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }               
            }
        }

        public void CheckForUpdates()
        {            
                try
                {
                    CleanUp();

                    WebClient downloadClient = new WebClient();
                    downloadClient.DownloadFile(UpdateUrl, LocalUpdateFile);
                    downloadClient.Dispose();

                    if (!File.Exists(LocalUpdateFile))
                        throw new FileNotFoundException("O arquivo local de atualização não foi encontrado!", LocalUpdateFile);

                    UpdateSaveFile localFile = DecodeSaveFile(LocalUpdateFile);

                    Version localVersion = Assembly.GetEntryAssembly().GetName().Version;
                    Version onlineVersion = Version.Parse(localFile.VersionString);

                    if (onlineVersion > localVersion)
                    {
                        if (MessageBox.Show(String.Format("Nova versão disponível, {0}\nDeseja instalar agora?", onlineVersion.ToString()), "Atualização", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            frmUpdater updateForm = new frmUpdater(localFile, GetPath(UpdateUrl));
                            updateForm.ShowDialog();
                        }
                    }
                    else
                    {
                          MessageBox.Show("Você já possui a versão mais recente!", "Atualização", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("Erro checando por atualizações\ntente novamente depois!\n\nErro:" + e.Message, "Atualização", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }            
        }

        private string GetPath(string UpdateUrl)
        {
            StringBuilder sb = new StringBuilder();
            String[] updatePieces = UpdateUrl.Split('/');
            for (int i = 0; i < updatePieces.Length -1; i++)
            {
                sb.Append(updatePieces[i] + "/");
            }
            return sb.ToString();
        }

        private UpdateSaveFile DecodeSaveFile(string LocalUpdateFile)
        {
            FileStream localFileStream = null;
                BinaryFormatter decoder = null;
                try
                {
                    localFileStream = File.Open(LocalUpdateFile, FileMode.Open, FileAccess.Read);
                    decoder = new BinaryFormatter();
                    return (UpdateSaveFile)decoder.Deserialize(localFileStream);
                }
                catch (Exception e)
                {
                    throw new InvalidDataException("O arquivo local de informação da atualização está corrompido!", e);
            }
                finally
                {
                    if (localFileStream != null)
                        localFileStream.Dispose();
                }

        }

        private void CleanUp()
        {
            DirectoryInfo di = new DirectoryInfo(Application.StartupPath);
            foreach (FileInfo fi in di.GetFiles("*.old", SearchOption.TopDirectoryOnly))
            {
                fi.Delete();
            }
        }

        private void wait(int milliseconds)
        {
            System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer();
            if (milliseconds == 0 || milliseconds < 0) return;
            //Console.WriteLine("start wait timer");
            timer1.Interval = milliseconds;
            timer1.Enabled = true;
            timer1.Start();
            timer1.Tick += (s, e) =>
            {
                timer1.Enabled = false;
                timer1.Stop();
                //Console.WriteLine("stop wait timer");
            };
            while (timer1.Enabled)
            {
                Application.DoEvents();
            }
        }
    }
}

using System;
using System.Windows.Forms;
//using NLog;
//using NLog.Targets;
//using NLog.Config;

namespace TPACSProxyManager
{
    public partial class testUI : Form
    {
        //private LoggingConfiguration _logconfig = null;
        //private FileTarget _logfile = null;

        private Server m_server = null;
        public testUI()
        {
            InitializeComponent();

            //_logconfig = new LoggingConfiguration();
            //_logfile = new FileTarget("logfile") { FileName = "${basedir}/logs/${shortdate}.log" };

            //_logconfig.AddRule(LogLevel.Info, LogLevel.Fatal, _logfile);

            //LogManager.Configuration = _logconfig;

            //Dicom.Log.NLogManager.Insta
            //logger = LogManager.GetCurrentClassLogger();
            //Dicom.Log.NLogManager.SetImplementation()

        }

        private void cmdStart_Click(object sender, EventArgs e)
        {
            if (cmdStart.Text == "Start")
            {
                cmdStart.Text = "Stop";

                m_server = new Server(null, System.Text.Encoding.UTF8, null);
                m_server.StartServer();
            }
            else
            {
                cmdStart.Text = "Start";
                if (m_server != null)
                {
                    m_server.StopServer();
                    m_server.Dispose();
                    m_server = null;
                }
            }
        }
    }
}

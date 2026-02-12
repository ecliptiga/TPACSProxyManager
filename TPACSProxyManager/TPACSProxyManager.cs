using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace TPACSProxyManager
{
    public partial class TPACSProxyManager : ServiceBase
    {
        private Server m_server = null;

        public TPACSProxyManager()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            m_server = new Server(null, System.Text.Encoding.GetEncoding(874), null);
            m_server.StartServer();
        }

        protected override void OnStop()
        {
            if (m_server != null)
            {
                m_server.StopServer();
                m_server.Dispose();
                m_server = null;
            }
        }
    }
}

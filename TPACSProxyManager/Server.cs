using Dicom;
using Dicom.Log;
using Dicom.Network;
using NLog.Config;
//using NLog;
using NLog.Targets;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TPACSProxyManager.Models;
using static System.Net.Mime.MediaTypeNames;

namespace TPACSProxyManager
{
    class Server : DicomService, IDicomServiceProvider, IDicomCStoreProvider, IDicomCEchoProvider
    {

        IDicomServer server = null;

        #region class_prop


        private int _listenport = 104;
        private string _calling_ae = "";
        private string _called_ae = "";
        private string _destinationip = "";
        private int _destinationport = 11112;
        private string _zettapacsconnectionstring = "";
        private string _outputpath = "";


        private Logger _currlog = null;
        private System.Globalization.CultureInfo _defaultcult = null;

        public int ListenPort
        {
            set
            {
                _listenport = value;
            }
            get
            {
                return _listenport;
            }
        }

        public string CallingAE
        {
            set
            {
                _calling_ae = value;
            }
            get
            {
                return _calling_ae;
            }
        }

        public string CalledAE
        {
            set
            {
                _called_ae = value;
            }

            get
            {
                return _called_ae;
            }

        }

        public string DestinationIP
        {
            set
            {
                _destinationip = value;
            }
            get
            {
                return _destinationip;
            }
        }

        public int DestinationPort
        {
            set
            {
                _destinationport = value;
            }
            get
            {
                return _destinationport;
            }
        }





        //declair Dictionary
        private static readonly DicomTransferSyntax[] AcceptedTransferSyntaxes = new DicomTransferSyntax[]
            {
               DicomTransferSyntax.ExplicitVRLittleEndian,
               DicomTransferSyntax.ExplicitVRBigEndian,
               DicomTransferSyntax.ImplicitVRLittleEndian
            };

        private static readonly DicomTransferSyntax[] AcceptedImageTransferSyntaxes = new DicomTransferSyntax[]
        {
               // Lossless
               DicomTransferSyntax.JPEGLSLossless,
               DicomTransferSyntax.JPEG2000Lossless,
               DicomTransferSyntax.JPEGProcess14SV1,
               DicomTransferSyntax.JPEGProcess14,
               DicomTransferSyntax.RLELossless,
               // Lossy
               DicomTransferSyntax.JPEGLSNearLossless,
               DicomTransferSyntax.JPEG2000Lossy,
               DicomTransferSyntax.JPEGProcess1,
               DicomTransferSyntax.JPEGProcess2_4,
               // Uncompressed
               DicomTransferSyntax.ExplicitVRLittleEndian,
               DicomTransferSyntax.ExplicitVRBigEndian,
               DicomTransferSyntax.ImplicitVRLittleEndian
        };
        #endregion



        public Server(INetworkStream stream, Encoding fallbackEncoding, Logger log) : base(stream, fallbackEncoding, log)
        {
            _defaultcult = new System.Globalization.CultureInfo("en-US");
            this.ListenPort = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ListenPort"));
            this.CallingAE = ConfigurationManager.AppSettings.Get("CallingAE");
            this.CalledAE = ConfigurationManager.AppSettings.Get("CalledAE");
            this.DestinationIP = ConfigurationManager.AppSettings.Get("DestinationIP");
            this.DestinationPort = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DestinationPort"));
            this._zettapacsconnectionstring = ConfigurationManager.AppSettings.Get("ZettaPACSConstring");
            this._outputpath = ConfigurationManager.AppSettings.Get("OutputPath");

            //set log for fo-dicom
            LogManager.SetImplementation(NLogManager.Instance);
            var config = new LoggingConfiguration();

            var target = new FileTarget("logfile")
            {
                FileName = "${basedir}/logs/${shortdate}.log"
            };
            config.AddTarget("logfile", target);
            config.LoggingRules.Add(new LoggingRule("*", NLog.LogLevel.Debug, target));
            NLog.LogManager.Configuration = config;
            _currlog = LogManager.GetLogger("logfile");
            //end setlog
        }

        public DicomCEchoResponse OnCEchoRequest(DicomCEchoRequest request)
        {
            return new DicomCEchoResponse(request, DicomStatus.Success);
        }

        public void OnConnectionClosed(Exception exception)
        {
            //throw new NotImplementedException();
        }

        public DicomCStoreResponse OnCStoreRequest(DicomCStoreRequest request)
        {
            //try
            //{

            //    string studyUID = request.Dataset.GetString(DicomTag.StudyInstanceUID);

            //    string accession_num =  GetAccessionFromOracleAsync(studyUID);

            //    if (accession_num != null && accession_num != string.Empty)
            //    {
            //        request.Dataset.AddOrUpdate(DicomTag.AccessionNumber, accession_num);
            //    }

            //    SaveDicomToDestinationPath(_outputpath, request);

            //}
            //catch (Exception ex)
            //{
            //    _currlog.Error("Get Charset Error: " + ex.Message);
            //}

            try
            {
                string pat_id = request.Dataset.GetSingleValueOrDefault<string>(DicomTag.PatientID,string.Empty);

                pat_id = Regex.Replace(pat_id, @"\s+", string.Empty);
                pat_id = pat_id.Trim('\0');

                if (!string.IsNullOrEmpty(pat_id))
                {
                    string byt = BitConverter.ToString(System.Text.Encoding.UTF8.GetBytes(pat_id));

                    //_currlog.Debug($"missing space {byt}");
                    _currlog.Debug($"Original Patient ID: '{pat_id}', Length: {pat_id.Length}");
                    char pad = '0';
                    if (pat_id.Length < 7)
                    {
                        pat_id = pat_id.PadLeft(7, pad);
                        request.Dataset.AddOrUpdate(DicomTag.PatientID, pat_id);
                        _currlog.Info($"Patient ID padded with zeros: {pat_id}");

                        // Verify the update
                        string verifyPat = request.Dataset.GetSingleValueOrDefault(DicomTag.PatientID, string.Empty);
                        _currlog.Info($"Patient ID updated - Before: '{request.Dataset.GetSingleValueOrDefault(DicomTag.PatientID, string.Empty).Trim()}' -> After: '{verifyPat}', Length: {verifyPat.Length}");
                    }
                    Forward_DicomDataSet(request);
                }
                else
                {
                    _currlog.Warn("Patient ID is null or empty");
                }


            }
            catch (Exception ex)
            {
                _currlog.Error($"Patient ID padding error: {ex.Message}");
            }

            return new DicomCStoreResponse(request, DicomStatus.Success);
        }

        private async void Forward_DicomDataSet(DicomCStoreRequest request)
        {
            var client = new DicomClient();
            client.AddRequest(request); 
            await client.SendAsync(_destinationip, _destinationport, false, _calling_ae, _called_ae, 30000);
        }

        private async void SaveDicomToDestinationPath(string DestinationPath,DicomCStoreRequest request)
        {
            if (!Directory.Exists(_outputpath))
            {
                Directory.CreateDirectory(_outputpath);
                _currlog.Info($"Create Folder{_outputpath}");
            }
            else
            {
                try
                {
                    DicomFile dcmfile = new DicomFile(request.Dataset);
                    string filename = request.Dataset.GetString(DicomTag.SOPInstanceUID);
                    string savefilename = Path.Combine(DestinationPath, $"{filename}.dcm" );
                    _currlog.Debug($"Write file {savefilename}");
                    dcmfile.Save(savefilename);
                    dcmfile = null;
                }
                catch (Exception ex)
                { 
                  _currlog.Error(ex.Message);  
                }
                
            }
        }

        //Get data from Oracle
        private string GetAccessionFromOracleAsync(string studyUid)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(_zettapacsconnectionstring))
                {
                    conn.Open();
                    string sql = "SELECT ACCESSION_NUM FROM TSTUDY WHERE STUDY_INST_UID = :std_uid AND ROWNUM = 1";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("std_uid", studyUid));
                        var result = cmd.ExecuteScalar();
                        return result?.ToString() ?? string.Empty;
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                _currlog.Error($"[DB ERROR] {ex.Message}", true);
                return string.Empty;
            }
        }


        public Task OnReceiveAssociationRequestAsync(DicomAssociation association)
        {

            foreach (var pc in association.PresentationContexts)
            {
                if (pc.AbstractSyntax == DicomUID.Verification) pc.AcceptTransferSyntaxes(AcceptedTransferSyntaxes);
                else if (pc.AbstractSyntax.StorageCategory != DicomStorageCategory.None) pc.AcceptTransferSyntaxes(AcceptedImageTransferSyntaxes);
            }

            return SendAssociationAcceptAsync(association);
        }


        public void StartServer()
        {
            var dict = DicomDictionary.Default;
            server = DicomServer.Create<Server>(_listenport);

        }

        public void StopServer()
        {
            if (server != null)
            {
                server.Stop();
                server.Dispose();
                server = null;
            }
        }

        Task IDicomServiceProvider.OnReceiveAssociationReleaseRequestAsync()
        {
            return SendAssociationReleaseResponseAsync();
        }

        void IDicomService.OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason)
        {
            
        }

        void IDicomService.OnConnectionClosed(Exception exception)
        {
           
        }

        public void OnCStoreRequestException(string tempFileName, Exception e)
        {
            //throw new NotImplementedException();
        }

        public void OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason)
        {
            //throw new NotImplementedException();
        }

    }
}

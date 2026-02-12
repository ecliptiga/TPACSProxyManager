using System;
using System.Text;
using System.Threading.Tasks;
using Dicom;
using Dicom.Log;
using Dicom.Network;
using System.IO;
using System.Configuration;

//using NLog;
using NLog.Targets;
using NLog.Config;

using MySql.Data.MySqlClient;
using TPACSProxyManager.Models;

using System.Data.SqlClient;
using System.Reflection;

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
        private string _hosxpconnectionstring = "";
        private string _pacsplusconnectionstring = "";
        private string _tpacsmwldbconstring = "";
        private string _tpacsmwltbname = "";

        private Logger _currlog = null;
        private System.Globalization.CultureInfo _defaultcult = null;

        //for remote destination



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

        public string HOSXPConnectionstring
        {
            set {
                _hosxpconnectionstring = value;
            }
            get {
                return _hosxpconnectionstring;
            }
        }

        public string PacsPlusConnectionString
        {
            set {
                _pacsplusconnectionstring = value;
            }
            get
            {
                return _pacsplusconnectionstring;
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


        #region InterfaceMethod

        public Server(INetworkStream stream, Encoding fallbackEncoding, Logger log) : base(stream, fallbackEncoding, log)
        {
            _defaultcult = new System.Globalization.CultureInfo("en-US");
           
            this.ListenPort = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ListenPort"));
            this.CallingAE = ConfigurationManager.AppSettings.Get("CallingAE");
            this.CalledAE = ConfigurationManager.AppSettings.Get("CalledAE");
            this.DestinationIP = ConfigurationManager.AppSettings.Get("DestinationIP");
            this.DestinationPort = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DestinationPort"));
            this.HOSXPConnectionstring = Convert.ToString(ConfigurationManager.AppSettings.Get("HosxpDBConstring"));
            this.PacsPlusConnectionString = Convert.ToString(ConfigurationManager.AppSettings.Get("PatientInfoDBConstring"));
            this._tpacsmwldbconstring = Convert.ToString(ConfigurationManager.AppSettings.Get("TPACSWorklistDBConstring"));
            this._tpacsmwltbname = Convert.ToString(ConfigurationManager.AppSettings.Get("TPACSWorklistTBName"));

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
            // //for examvue 
            // ////get series UID
            //var seriesUID = request.Dataset.GetSingleValue<string>(DicomTag.SeriesInstanceUID);
            //var studyUID = seriesUID.Substring(0, seriesUID.LastIndexOf("."));
            // ////get instant number090
            // //var instNumber = request.Dataset.GetSingleValue<string>(DicomTag.InstanceNumber);

            // ////change last charactor of series UID by instant number
            // //string chageSereiesUID = seriesUID.Remove(seriesUID.Length - 1, 1) + instNumber;
            // //request.Dataset.AddOrUpdate(DicomTag.SeriesInstanceUID, chageSereiesUID);

            //for pz not have study description
            //var strProtocalname = request.Dataset.GetSingleValue<string>(DicomTag.ProtocolName);
            //request.Dataset.AddOrUpdate(DicomTag.StudyDescription, strProtocalname);

            //request.Dataset.AddOrUpdate(DicomTag.SpecificCharacterSet, "ISO_IR 166");
            //string seriesdesc = request.Dataset.GetSingleValue<String>(DicomTag.SeriesDescription);
            //request.Dataset.AddOrUpdate<string>(DicomTag.BodyPartExamined, System.Text.Encoding.GetEncoding(874), seriesdesc);
            //request.Dataset.AddOrUpdate(DicomTag.StudyInstanceUID, studyUID);
            //_currlog.Debug($"Series UID:{seriesUID}");
            //_currlog.Debug($"Study UID:{studyUID}");
            //Forward_DicomDataSet(request);
            //return new DicomCStoreResponse(request, DicomStatus.Success);

            //------------------------------------------Special for Study Desc Has THAI--------------------------------------
            //string hn = request.Dataset.GetSingleValue<string>(DicomTag.PatientID);
            //var accessionno = request.Dataset.GetSingleValue<string>(DicomTag.AccessionNumber);


            ////_currlog.Info("Get Patient info from Hosxp where HN: " + hn);
            //_currlog.Info($@"Get Patient info from TPACSWorklist where HN: {hn} and Accession:{accessionno} ");

            //if ((!string.IsNullOrEmpty(hn))&&(!string.IsNullOrEmpty(accessionno)))
            //{
            //    //PatientInfomation pt = GetPatientInfoFromDatabase(hn);
            //    StudyInfo st = GetStudyInfoFromTPACSMWLDB(hn, accessionno);

            //    if (st != null)
            //    {
            //        _currlog.Info($@"PatientID:{st.PatientID} AccessionNO: {st.AccessionNumber} StudyDesc:{st.StudyDescription}");
            //        request.Dataset.AddOrUpdate(DicomTag.StudyDescription, System.Text.Encoding.GetEncoding(874), st.StudyDescription);
            //        //string patientname = request.Dataset.GetSingleValue<string>(DicomTag.PatientName);
            //        request.Dataset.AddOrUpdate(DicomTag.PatientName, System.Text.Encoding.GetEncoding(874), Regex.Replace($@"{st.ForeName}^{st.LastName}", @"\s+", ""));
            //        string patientname2 = request.Dataset.GetSingleValue<string>(DicomTag.PatientName);
            //        _currlog.Debug($@"PatientID:{st.PatientID} PaitentName:{patientname2} AccessionNO: {st.AccessionNumber} StudyDesc:{st.StudyDescription}");
            //        //set iscomplete = Y
            //        SetStudyIsComplete(st.PatientID, st.AccessionNumber);
            //        Forward_DicomDataSet(request);
            //        return new DicomCStoreResponse(request, DicomStatus.Success);
            //    }
            //    else
            //    {
            //        return new DicomCStoreResponse(request, DicomStatus.InvalidAttributeValue);
            //    }
            //}
            //else
            //{
            //    return new DicomCStoreResponse(request, DicomStatus.MissingAttribute);
            //}
            //_currlog.Info("Get Patient info from PacsPlus where HN:" + hn);
            //string _enc = request.Dataset.GetSingleValue<string>(DicomTag.SpecificCharacterSet);
            //------------------------------------------Special for Study Desc Has THAI--------------------------------------

            //----Edit for Change PatientName Encodig
            try
            {
                //for Canon Encoding Change
                //var charset = request.Dataset.GetSingleValue<string>(DicomTag.SpecificCharacterSet);
                //var manufactuer = request.Dataset.GetSingleValue<string>(DicomTag.Manufacturer);
                //if (manufactuer == "Canon Inc.")
                //{

                //    var patientname = request.Dataset.GetSingleValue<string>(DicomTag.PatientName);
                //    _currlog.Info(patientname + "DICOM Charsset is ISO_IR 6");
                //    byte[] bpatientname_utf8 = Encoding.ASCII.GetBytes(patientname);
                //    byte[] bpatientname_874 = System.Text.Encoding.Convert(Encoding.ASCII, System.Text.Encoding.GetEncoding(874), bpatientname_utf8);
                //    var patientname_874 = System.Text.Encoding.GetEncoding(874).GetString(bpatientname_874);
                //    request.Dataset.AddOrUpdate<string>(DicomTag.PatientName, Encoding.GetEncoding(874), patientname_874);
                //}
                if ((request.Dataset.GetString(DicomTag.Modality) == "CR" || request.Dataset.GetString(DicomTag.Modality) == "DX") && (request.Dataset.GetString(DicomTag.SpecificCharacterSet) == "ISO_IR 192" || request.Dataset.GetString(DicomTag.SpecificCharacterSet) == "ISO_IR 166"))
                {
                    request.Dataset.AddOrUpdate(DicomTag.SpecificCharacterSet, "ISO_IR 166");
                    DicomPersonName dp = new DicomPersonName(DicomTag.PatientName, Encoding.GetEncoding(874), request.Dataset.GetString(DicomTag.PatientName));
                    request.Dataset.AddOrUpdate(DicomTag.PatientName, Encoding.GetEncoding(874), dp.Prefix + " " + dp.Last + " " + dp.First);
                    Forward_DicomDataSet(request);
                }
                else // otherdicom
                {

                    PPPatientInfo pp = GetPatientInforFromPacsPlus(request.Dataset.GetString(DicomTag.PatientID));
                    if (pp != null)
                    {
                        request.Dataset.AddOrUpdate(DicomTag.SpecificCharacterSet, "ISO_IR 166");
                        DicomPersonName dp = new DicomPersonName(DicomTag.PatientName, Encoding.GetEncoding(874), pp.PName);
                        request.Dataset.AddOrUpdate(DicomTag.PatientName, Encoding.GetEncoding(874), dp.Prefix + " " + dp.Last + " " + dp.First);
                        request.Dataset.AddOrUpdate(DicomTag.PatientBirthDate, pp.PBirthDate);
                        request.Dataset.AddOrUpdate(DicomTag.PatientSex, pp.PSex);
                        Forward_DicomDataSet(request);
                    }
                    else
                    {
                        string currpath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                        currpath = Path.Combine(currpath, "missingfile");
                        string path = Path.Combine(currpath, request.Dataset.GetString(DicomTag.StudyInstanceUID));

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        string sopuid = request.Dataset.GetString(DicomTag.SOPInstanceUID);
                        string filename = Path.Combine(path, sopuid + ".dcm");

                        request.File.Save(filename);
                    }
                }

            }
            catch (Exception ex)
            {
                _currlog.Error("Get Charset Error: " + ex.Message);
            }
            //-----End Edit
            
            return new DicomCStoreResponse(request, DicomStatus.Success);
        }

        private void SaveDicomModify()
        { 
        
        }

        private async void Forward_DicomDataSet(DicomCStoreRequest request)
        {
            //send the dicom data set to tpacs server
            var client = new DicomClient();
            client.AddRequest(request);
            
            await client.SendAsync(_destinationip, _destinationport, false, _calling_ae, _called_ae, 30000);
        }

        public void OnCStoreRequestException(string tempFileName, Exception e)
        {
            //throw new NotImplementedException();
        }

        public void OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason)
        {
            //throw new NotImplementedException();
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

        private PPPatientInfo GetPatientInforFromPacsPlus(string hn)
        {
            SqlConnection m_con = null;
            SqlCommand m_cmd = null;
            SqlDataReader m_rd = null;
            PPPatientInfo pt = null;

            try
            {
                m_con = new SqlConnection(_pacsplusconnectionstring);
                m_con.Open();
                m_cmd = new SqlCommand();
                m_cmd.Connection = m_con;
                //m_cmd.CommandText = String.Format("select PID, PName, PSex, PBirthDate from PatientTab where PID = '{0}'", hn);
                m_cmd.CommandText = String.Format("select ptn_id,ptn_name,sex,birth_date from patient1 where ptn_id = '{0}'", hn);
                m_rd = m_cmd.ExecuteReader();
                while (m_rd.Read())
                {
                    pt = new PPPatientInfo();
                    if (m_rd["ptn_id"] != DBNull.Value)
                    {
                        pt.HN = Convert.ToString(m_rd["ptn_id"]).Trim();
                    }

                    if (m_rd["ptn_name"] != DBNull.Value)
                    {
                        pt.PName = Convert.ToString(m_rd["ptn_name"]).Trim();
                    }

                    if (m_rd["sex"] != DBNull.Value)
                    {
                        pt.PSex = Convert.ToString(m_rd["sex"]).Trim();
                    }

                    if (m_rd["birth_date"] != DBNull.Value)
                    {
                        pt.PBirthDate = Convert.ToString(m_rd["birth_date"]).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                _currlog.Error("Get Patient Info from Database Error:" + ex.ToString());
                pt = null;
            }
            finally
            {
                if (m_con != null)
                {
                    m_con.Close();
                    m_con.Dispose();
                    m_con = null;
                }

                if (m_cmd != null)
                {
                    m_cmd.Dispose();
                    m_cmd = null;
                }
            }
            return pt;
        }

        private void SetStudyIsComplete(string PatientID, string AccessionNo)
        {
            MySqlConnection m_con = null;
            MySqlCommand m_cmd = null;
            StudyInfo st = null;
            try
            {
                m_con = new MySqlConnection(_tpacsmwldbconstring);
                m_con.Open();
                m_cmd = new MySqlCommand();
                m_cmd.Connection = m_con;
                //m_cmd.CommandText = $@"select AccessionNumber,PatientID,ExamDescription from {_tpacsmwltbname} where PatientID = {PatientID} and AccessionNumber = {AccessionNo}";
                m_cmd.CommandText = $@"update {_tpacsmwltbname} set IsComplete ='Y' where PatientID = @PatientID and AccessionNumber = @AccessionNumber";
                m_cmd.Parameters.AddWithValue("@PatientID", PatientID);
                m_cmd.Parameters.AddWithValue("@AccessionNumber", AccessionNo);
                m_cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _currlog.Error("Update IsComplete Status Database Error:" + ex.ToString());
            }
            finally
            {
                if (m_con != null)
                {
                    m_con.Close();
                    m_con.Dispose();
                    m_con = null;
                }

                if (m_cmd != null)
                {
                    m_cmd.Dispose();
                    m_cmd = null;
                }
            }
        }

        private StudyInfo GetStudyInfoFromTPACSMWLDB(string PatientID, string AccessionNo)
        {
            MySqlConnection m_con = null;
            MySqlCommand m_cmd = null;
            MySqlDataReader m_rd = null;
            StudyInfo st = null;
            try
            {
                m_con = new MySqlConnection(_tpacsmwldbconstring);
                m_con.Open();
                m_cmd = new MySqlCommand();
                m_cmd.Connection = m_con;
                m_cmd.CommandText = $@"select AccessionNumber,PatientID,ExamDescription,ForeName,Surname from {_tpacsmwltbname} where PatientID = {PatientID} and AccessionNumber = {AccessionNo}";
                m_rd = m_cmd.ExecuteReader();

                while (m_rd.Read())
                {
                    st = new StudyInfo();
                    //AccessionNumber
                    if (m_rd[0] != DBNull.Value)
                    {
                        st.AccessionNumber = Convert.ToString(m_rd[0]).Trim();
                    }
                    //PatientID
                    if (m_rd[1] != DBNull.Value)
                    {
                        st.PatientID = Convert.ToString(m_rd[1]).Trim();
                    }
                    //ExamDescription
                    if (m_rd[2] != DBNull.Value)
                    {
                        st.StudyDescription = Convert.ToString(m_rd[2]).Trim();
                    }
                    if (m_rd[3] != DBNull.Value)
                    {
                        st.ForeName = Convert.ToString(m_rd[3]).Trim();
                    }
                    if (m_rd[4] != DBNull.Value)
                    {
                        st.LastName = Convert.ToString(m_rd[4]).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                _currlog.Error("Get StudyInfo from Database Error:" + ex.ToString());
            }
            finally
            {
                if (m_con != null)
                {
                    m_con.Close();
                    m_con.Dispose();
                    m_con = null;
                }

                if (m_cmd != null)
                {
                    m_cmd.Dispose();
                    m_cmd = null;
                }
            }
            return st;

        }

        private PatientInfomation GetPatientInfoFromDatabase(string hn)
        {
            MySqlConnection m_con = null;
            MySqlCommand m_cmd = null;
            MySqlDataReader m_rd = null;
            PatientInfomation pt = null;
            try
            {
                m_con = new MySqlConnection(_hosxpconnectionstring);
                m_con.Open();
                m_cmd = new MySqlCommand();
                m_cmd.Connection = m_con;
                m_cmd.CommandText = String.Format("select b.hn,b.pname,b.fname,b.lname,b.birthday,c.name from patient as b,sex as c where b.hn = {0} and b.sex = c.code", hn);
                m_rd = m_cmd.ExecuteReader();

                while (m_rd.Read())
                {
                    pt = new PatientInfomation();
                    //hn
                    if (m_rd[0] != DBNull.Value)
                    {
                        pt.HN    = Convert.ToString(m_rd[0]).Trim();
                    }
                    //pname
                    if (m_rd[1] != DBNull.Value)
                    {
                        pt.Pname   = Convert.ToString(m_rd[1]).Trim();
                    }
                    //fname
                    if (m_rd[2] != DBNull.Value)
                    {
                        pt.Fname = Convert.ToString(m_rd[2]).Trim();
                    }
                    //lname
                    if (m_rd[3] != DBNull.Value)
                    {
                        pt.Lname = Convert.ToString(m_rd[3]).Trim();
                    }
                    //birthday
                    if (m_rd[4] != DBNull.Value)
                    {
                        pt.BirthDate    = Convert.ToDateTime(m_rd[4]);
                    }
                    //sex
                    if (m_rd[5] != DBNull.Value)
                    {
                        string sex = Convert.ToString(m_rd[5]).Trim();

                        if (sex == "ชาย")
                        {
                            pt.Sex = "M";
                        }
                        else
                        {
                            pt.Sex = "F";
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _currlog.Error("Get Patient Info from Database Error:" + ex.ToString());
            }
            finally
            {
                if (m_con != null)
                {
                    m_con.Close();
                    m_con.Dispose();
                    m_con = null;
                }

                if (m_cmd != null)
                {
                    m_cmd.Dispose();
                    m_cmd = null;
                }
            }
            return pt;
        }

       
        #endregion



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
            //throw new NotImplementedException();
        }

        void IDicomService.OnConnectionClosed(Exception exception)
        {
            //throw new NotImplementedException();
        }
    }
}

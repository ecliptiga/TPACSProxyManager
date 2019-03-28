using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dicom;
using Dicom.Log;
using Dicom.Network;
using System.IO;


namespace TPACSProxyManager
{
    class Server: DicomService, IDicomServiceProvider, IDicomCStoreProvider, IDicomCEchoProvider
    {

        IDicomServer server = null;
        #region class_prop
        private string _storagepath = @".\DICOM";
        private int _listenport = 104;
        private string _destinationip = "";
        private int _destinationport = 11112;
        private string _destinationae = "";

        public string StoragePath {
            set
            {
                _storagepath = value;
            }
            get
            {
                return _storagepath;
            }
        }


        public int ListenPort {
            set
            {
                _listenport = value;
            }
            get
            {
                return _listenport;
            }
        }


        public string DestinationIP {
            set
            {
                _destinationip = value;
            }
            get
            {
                return _destinationip;
            }
        }

     
        public int DestinationPort {
            set {
                _destinationport = value;
            }
            get {
                return _destinationport;
            }
        }

        public string DestinationAE {
            set
            {
                _destinationae = value;
            }
            get
            {
                return _destinationae;
            } }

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

        }

        public DicomCEchoResponse OnCEchoRequest(DicomCEchoRequest request)
        {
            return new DicomCEchoResponse(request, DicomStatus.Success);
        }

        public void OnConnectionClosed(Exception exception)
        {
            throw new NotImplementedException();
        }

        public DicomCStoreResponse OnCStoreRequest(DicomCStoreRequest request)
        {
            var studyUid = request.Dataset.GetSingleValue<string>(DicomTag.StudyInstanceUID);
            var instUid = request.SOPInstanceUID.UID;

            var path = Path.GetFullPath(this._storagepath);
            path = Path.Combine(path, studyUid);

            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            path = Path.Combine(path, instUid) + ".dcm";

            request.File.Save(path);

            return new DicomCStoreResponse(request, DicomStatus.Success);
        }

        public void OnCStoreRequestException(string tempFileName, Exception e)
        {
            throw new NotImplementedException();
        }

        public void OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason)
        {
            throw new NotImplementedException();
        }

        public Task OnReceiveAssociationReleaseRequestAsync()
        {
            throw new NotImplementedException();
        }

        public Task OnReceiveAssociationRequestAsync(DicomAssociation association)
        {
            if (association.CalledAE != "STORESCP")
            {
                return SendAssociationRejectAsync(
                    DicomRejectResult.Permanent,
                    DicomRejectSource.ServiceUser,
                    DicomRejectReason.CalledAENotRecognized);
            }

            foreach (var pc in association.PresentationContexts)
            {
                if (pc.AbstractSyntax == DicomUID.Verification) pc.AcceptTransferSyntaxes(AcceptedTransferSyntaxes);
                else if (pc.AbstractSyntax.StorageCategory != DicomStorageCategory.None) pc.AcceptTransferSyntaxes(AcceptedImageTransferSyntaxes);
            }

            return SendAssociationAcceptAsync(association);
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
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPACSProxyManager.Models
{
    public class StudyInfo
    {
        public string PatientID { get; set; }
        public string ForeName { get; set; }

        public string LastName { get; set; }
        public string AccessionNumber { get; set; }
        public string StudyDescription { get; set; }
        public string ReferringPhysician { get; set; }
        public string PerformingPhysician { get; set; }
    }
}

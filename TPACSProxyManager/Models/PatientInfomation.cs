using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPACSProxyManager.Models
{
    public class PatientInfomation
    {
        public string HN { set; get; }
        public string Pname { set; get; }
        public string Fname { set; get; }
        public string Lname { set; get; }
        public DateTime BirthDate { set; get; }
        public string Sex { set; get; }

        public string Fullname
        {
            get { return this.Pname + " " + this.Fname + " " + this.Lname; }
        }
    }
}

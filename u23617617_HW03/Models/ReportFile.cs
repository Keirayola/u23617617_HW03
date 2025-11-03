using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23617617_HW03.Models.Reports
{
    public class ReportFile
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
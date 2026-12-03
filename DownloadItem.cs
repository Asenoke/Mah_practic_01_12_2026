using System;
using System.Collections.Generic;
using System.Text;

namespace Mah_practic_01_12_2026
{
    public class DownloadItem
    {
        public string FileName { get; set; }
        public string SizeText { get; set; }    
        public string SpeedText { get; set; }    
        public double Progress { get; set; }      
        public string Status { get; set; }        
        public string Url { get; set; }
        public string SavePath { get; set; }
        public DateTime AddedAt { get; set; }
    }
}

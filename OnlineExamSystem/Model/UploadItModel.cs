using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OnlineExamSystem.Model
{
    [Serializable]
    public class UploadItModel
    {
        public int UploadID { get; set; }

        public string TeamName { get; set; }

        public string EventDescription { get; set; }

        public byte[] Media { get; set; }      
        public int voteCount { get; set; }
    }
}
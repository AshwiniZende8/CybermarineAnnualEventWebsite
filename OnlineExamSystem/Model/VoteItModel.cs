using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OnlineExamSystem.Model
{
    public class VoteItModel
    {
        public int VoteId { get; set; }

        public int UserId { get; set; }

        public int UploadID { get; set; }

        public int Vote { get; set; }
    }
}
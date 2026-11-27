using System;
using System.ComponentModel.DataAnnotations;

namespace EFCoreDemo3.Models
{
    public class BTbl
    {
        [Key]
        public Int64 BID { get; set; }
        public string BName { get; set; }
        public Int64  AID { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace EFCoreDemo3.Models
{
    public class ATbl
    {
        [Key]
        public Int64  AID { get; set; }
        public string AName { get; set; }
    }
}

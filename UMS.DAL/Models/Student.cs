using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UMS.DAL.Models
{
    public class Student: BaseEntity
    {
        [Required]
        public string Fname { get; set; }
        [Required]
        public string Lname { get; set; }
        public int ParentID { get; set; }
        public Parent Parent { get; set; }
    }
}

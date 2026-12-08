using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using UMS.DAL.Models;

namespace UMS.BLL.Dto
{
    public class StudentRequestDto
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
    }
}

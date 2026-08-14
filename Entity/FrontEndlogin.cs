using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBhotel.Entity
{
    public class FrontEndlogin
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public required string username { get; set; }
        [MaxLength(8)]
        public required string password { get; set; }   
    }
}

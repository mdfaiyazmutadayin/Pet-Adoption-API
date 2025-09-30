using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Pets
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("Shel")]
        public int shelter_id { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }

        public string Gender { get; set; }

        public string Status { get; set; }

        public virtual Shelter Shel { get; set; }



    }
}

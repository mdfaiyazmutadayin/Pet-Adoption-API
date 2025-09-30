using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class AdoptionRequest
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; }

        [ForeignKey("Cut")]
        public int customer_id { get; set; }
        public virtual Customer Cut { get; set; }


        [ForeignKey("pet")]
        public int pet_id { get; set; }
        public virtual Pets pet { get; set; }






    }
}

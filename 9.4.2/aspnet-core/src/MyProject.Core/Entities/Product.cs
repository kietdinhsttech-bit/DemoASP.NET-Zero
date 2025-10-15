using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyProject.Entities
{
    public class Product:Entity<int>
    {
        public string Name {get; set;}

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}

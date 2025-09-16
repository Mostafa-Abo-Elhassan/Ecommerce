using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Photo : BaseEntity<int>
    {
        public string IamgName { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

    }
}

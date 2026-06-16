using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomerce.domain.entity.identity
{
    public class rsetpassowerd
    {
        public Guid Id {  get; set; }
        public string userid {  get; set; }
        public TimeOnly expierd { get; set; } = new TimeOnly();

        public string token { get; set; }
    }
}

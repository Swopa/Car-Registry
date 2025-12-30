using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Domain.Objects
{
    public class Model : EntityStructure
    {
        public string Name { get; set; }
        public int MarkId { get; set; }
        public Mark Mark { get; set; }
    }
}

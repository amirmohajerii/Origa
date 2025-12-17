using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.User
{
    public class User
    {
        public Guid id {  get; set; }
        public string name { get; set; } = null!;
        public string? address { get; set; }
    }
}

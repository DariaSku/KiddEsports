using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataManagement.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string PrimaryContact { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public int Points { get; set; }

        public override string ToString()
        {
            return $"{Id},{TeamName},{PrimaryContact},{ContactPhone},{ContactEmail},{Points}";
        }
    }
}

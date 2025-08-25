using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataManagement.Models
{
    public class ResultView
    {
        public int Id { get; set; }
        public string Team { get; set; } = string.Empty;
        public string Opposition { get; set; } = string.Empty;
        public string Event { get; set; } = string.Empty;
        public string Game { get; set; } = string.Empty;
        public string GameResult { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Id},{Team},{Opposition},{Event},{Game},{GameResult}";
        }
    }
}

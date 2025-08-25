using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataManagement.Models
{
    public class Result
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int OppositionId { get; set; }
        public int GameId { get; set; }
        public int EventId { get; set; }
        public int GameResultId { get; set; }
    }
}

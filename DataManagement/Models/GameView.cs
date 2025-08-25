using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataManagement.Models
{
    public class GameView
    {
        public int Id { get; set; }
        public string GameName { get; set; } = string.Empty;
        public string GameType { get; set; } = string.Empty;
    }
}

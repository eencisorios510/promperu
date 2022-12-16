using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
    public class Response
    {
        public string href { get; set; }
        public bool status { get; set; }
        public string titleMessage {get; set;}
        public string message { get; set; }
        public string data { get; set; }
    }
}

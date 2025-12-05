using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6Workshop
{
    internal class Song
    {
        public string Title { get; set; }
        public int DurationInSeconds { get; set; }

        public override string ToString() => $"{Title} ({DurationInSeconds}s)";
    }
}

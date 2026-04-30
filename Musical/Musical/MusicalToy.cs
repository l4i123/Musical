using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Musical;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WpfMusicalToys.Models
{
    class MusicalToy
    {
        public int Id { get; set; }
        public string Caption { get; set; }
        public string Manufacturer { get; set; }
        public int AgeInMonths { get; set; }
        public List<ToyMelody> Melodies { get; set; } = new List<ToyMelody>();

        [NotMapped]
        public Dictionary<string, ToyMelody> MelodiesDict
        {
            get
            {
                if (Melodies == null) return new Dictionary<string, ToyMelody>();
                return Melodies.ToDictionary(m => m.Name, m => m);
            }
        }
    }
}



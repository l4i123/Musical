using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;
using Musical;

namespace WpfMusicalToys.Models
{
    class ToysContext
    {
        public List<MusicalToy> MusicalToys { get; set; }

        public ToysContext()
        {
            MusicalToys = new List<MusicalToy>
            {
                new MusicalToy
                {
                    Id = 1,
                    Caption = "Мече с музика",
                    Manufacturer = "ToyCo",
                    AgeInMonths = 12,
                    Melodies = new List<ToyMelody>
                    {
                        new ToyMelody { Id = 1, Name = "Lullaby", Composer = "Mozart" },
                        new ToyMelody { Id = 2, Name = "Happy Song", Composer = "Unknown" }
                    }
                },
                new MusicalToy
                {
                    Id = 2,
                    Caption = "Пиано за деца",
                    Manufacturer = "KidsMusic",
                    AgeInMonths = 24,
                    Melodies = new List<ToyMelody>
                    {
                        new ToyMelody { Id = 3, Name = "Lullaby", Composer = "Mozart" },
                        new ToyMelody { Id = 4, Name = "Dance", Composer = "Beethoven" }
                    }
                },
                new MusicalToy
                {
                    Id = 3,
                    Caption = "Музикална топка",
                    Manufacturer = "BallFun",
                    AgeInMonths = 18,
                    Melodies = new List<ToyMelody>
                    {
                        new ToyMelody { Id = 5, Name = "Happy Song", Composer = "Unknown" }
                    }
                }
            };
        }

        public MusicalToy FindFirstByCaption(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return null;

            return MusicalToys
                .FirstOrDefault(x => x.Caption.ToLower().Contains(searchText.ToLower()));
        }

        public MusicalToy FindNextByMelody(string melodyName, int currentId)
        {
            if (string.IsNullOrWhiteSpace(melodyName))
                return null;

            return MusicalToys
                .Where(x => x.Melodies.Any(m => m.Name == melodyName) && x.Id > currentId)
                .OrderBy(x => x.Id)
                .FirstOrDefault();
        }
    }
}

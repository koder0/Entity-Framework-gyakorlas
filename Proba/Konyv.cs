using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proba
{
    public class Konyv
    {
        public Konyv(string cim, string szerzo, int oldalszam)
        {
            Cim = cim;
            Szerzo = szerzo;
            Oldalszam = oldalszam;
        }

        public int Id { get; set; }

        [Required]
        public string Cim { get; set; }
        
        [StringLength(100)]
        public string Szerzo { get; set; }
        public int Oldalszam { get; set; }

    }
}

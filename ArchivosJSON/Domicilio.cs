using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchivosJSON
{
    internal class Domicilio
    {
        private string calle;
        private int numero;
        public string Calle
        {
            get { return calle; }
            set { calle = value; }
        }
        public int Numero
        {
            get { return numero; }
            set { numero = value; }
        }
    }
}

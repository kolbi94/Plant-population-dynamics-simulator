using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Puffancs : Növény
    {
        public Puffancs(string n, int t) : base(n, t)
        {
        }

        public override void SugárzásIgény(Bolygó b)
        {
            b.alfaAdd(10);
        }
        public override bool ÉletképességEllenőrzés()
        {
            if (tápanyag <= 0 || tápanyag > 10)
            {
                return false;
            }
            return true;
        }
        public override void Elfogad(Sugárzás s)
        {
            s.Látogat(this);
        }
    }
}

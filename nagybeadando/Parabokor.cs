using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Parabokor : Növény
    {
        public Parabokor(string n, int t) : base(n, t)
        {
        }

        public override void SugárzásIgény(Bolygó b)
        {
            return;
        }
        public override bool ÉletképességEllenőrzés()
        {
            if(tápanyag <= 0)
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

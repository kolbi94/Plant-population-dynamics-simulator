using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Deltafa : Növény
    {
        public Deltafa(string n, int t) : base(n, t)
        {
        }

        public override void SugárzásIgény(Bolygó b)
        {
            if(tápanyag < 5)
            {
                b.deltaAdd(4);
            }
            if(tápanyag <= 10 && tápanyag >= 5)
            {
                b.deltaAdd(1);
            }
        }
        public override bool ÉletképességEllenőrzés()
        {
            if (tápanyag <= 0)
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

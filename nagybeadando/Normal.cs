using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Normal : Sugárzás
    {
        public Normal(Bolygó b) : base(b)
        {
        }

        public override string ToString()
        {
            return "Normal";
        }

        public override void Látogat(Parabokor p)
        {
            p.Tápanyagcsökken(1);
        }
        public override void Látogat(Deltafa d)
        {
            d.Tápanyagcsökken(1);
        }
        public override void Látogat(Puffancs pu)
        {
            pu.Tápanyagcsökken(1);
        }
    }
}

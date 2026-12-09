using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Alfa : Sugárzás
    {
        public Alfa(Bolygó b) : base(b)
        {
        }

        public override string ToString()
        {
            return "Alfa";
        }

        public override void Látogat(Parabokor p)
        {
            p.Tápanyagnő(1);
        }
        public override void Látogat(Deltafa d)
        {
            d.Tápanyagcsökken(3);
        }
        public override void Látogat(Puffancs pu)
        {
            pu.Tápanyagnő(2);
        }
    }
}

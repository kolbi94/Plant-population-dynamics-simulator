using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Delta : Sugárzás
    {
        public Delta(Bolygó b) : base(b)
        {
        }

        public override string ToString()
        {
            return "Delta";
        }

        public override void Látogat(Parabokor p)
        {
            p.Tápanyagnő(1);
        }
        public override void Látogat(Deltafa d)
        {
            d.Tápanyagnő(4);
        }
        public override void Látogat(Puffancs pu)
        {
            pu.Tápanyagcsökken(2);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public abstract class Sugárzás
    {
        protected Bolygó bolygó;
        public Sugárzás(Bolygó b)
        {
            bolygó = b;
        }

        public void Alkalmaz()
        {
            foreach(var n in bolygó.növények)
            {
                if (n.él)
                {
                    n.Elfogad(this);
                }
            }
        }
        public abstract void Látogat(Parabokor p);
        public abstract void Látogat(Deltafa d);
        public abstract void Látogat(Puffancs pu);
    }
}

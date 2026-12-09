using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public class Bolygó
    {
        private int alfaIgény;
        private int deltaIgény;
        public Sugárzás sugárzás { get; private set; }
        public List<Növény> növények { get; private set; }

        public Bolygó()
        {
            alfaIgény = 0;
            deltaIgény = 0;
            sugárzás = new Normal(this);
            növények = [];
        }

        public void ÚjNap()
        {
            sugárzás.Alkalmaz();
            alfaIgény = 0;
            deltaIgény = 0;
            sugárzás = SugárzásKsz();
        }

        public Sugárzás SugárzásKsz()
        {
            foreach (var n in növények)
            {
                if (!n.ÉletképességEllenőrzés())
                {
                    n.Elpusztul();
                }
                if (n.él)
                {
                    n.SugárzásIgény(this);
                }
            }
            if (alfaIgény - deltaIgény >= 3)
            {
                return new Alfa(this);
            }
            else if (deltaIgény - alfaIgény >= 3)
            {
                return new Delta(this);
            }
            else
            {
                return new Normal(this);
            }
        }

        public void alfaAdd(int n)
        {
            alfaIgény += n;
        }
        public void deltaAdd(int n)
        {
            deltaIgény += n;
        }

        public Növény legerősebb()
        {
            Növény max = null;
            foreach (var n in növények)
            {
                if(max == null && n.él)
                {
                    max = n;
                }
                if(max != null && n.él)
                {
                    if (max.tápanyag < n.tápanyag)
                    {
                        max = n;
                    }
                }
            }
            return max;
        }
    }
}

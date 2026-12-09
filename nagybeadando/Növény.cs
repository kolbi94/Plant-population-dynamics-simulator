using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nagybeadando
{
    public abstract class Növény
    {
        public int tápanyag { get; protected set; }
        public string név { get; protected set; }
        public bool él { get; protected set; }

        public Növény(string n, int t)
        {
            if(t <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            név = n;
            tápanyag = t;
            él = true;
        }
        public abstract void SugárzásIgény(Bolygó b);
        public abstract bool ÉletképességEllenőrzés();
        public void Tápanyagnő(int n)
        {
            tápanyag += n;
        }
        public void Tápanyagcsökken(int n)
        {
            tápanyag -= n;
        }
        public abstract void Elfogad(Sugárzás s);
        public void Elpusztul()
        {
            tápanyag = 0;
            él = false;
        }
    }
}

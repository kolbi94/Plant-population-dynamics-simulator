namespace nagybeadando
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg a fájl nevét: ");
            string fajlNev = Console.ReadLine();

            string[] sorok = File.ReadAllLines("../../../" + fajlNev);

            Console.WriteLine("A fájl tartalma:");
            foreach(string s in sorok)
            {
                Console.WriteLine(s);
            }
            int napokSzama = int.Parse(sorok[0]);
            Bolygó bg = new Bolygó();

            for(int i = 1; i < sorok.Length; i++)
            {
                string[] noveny = sorok[i].Split(' ');
                if (noveny[1] == "p")
                {
                    bg.növények.Add(new Puffancs(noveny[0], int.Parse(noveny[2])));
                }
                else if (noveny[1] == "d")
                {
                    bg.növények.Add(new Deltafa(noveny[0], int.Parse(noveny[2])));
                }
                else if (noveny[1] == "b")
                {
                    bg.növények.Add(new Parabokor(noveny[0], int.Parse(noveny[2])));
                }
            }

            for(int i = 0; i < napokSzama; i++)
            {
                Console.WriteLine("Nap: " + (i+1) + " Sugárzás: " + bg.sugárzás);
                foreach(var n in bg.növények)
                {
                    if(n is Parabokor)
                    {
                        Console.WriteLine("Parabokor, " + "Név: " + n.név + " Tápanyag: " + n.tápanyag + " Él-e: " + n.él);
                    }
                    else if(n is Deltafa)
                    {
                        Console.WriteLine("Deltafa, " + "Név: " + n.név + " Tápanyag: " + n.tápanyag + " Él-e: " + n.él);
                    }
                    else
                    {
                        Console.WriteLine("Puffancs, " + "Név: " + n.név + " Tápanyag: " + n.tápanyag + " Él-e: " + n.él);
                    }
                    
                }
                bg.ÚjNap();
                Console.WriteLine("\n");
            }
            Növény legerosebb = bg.legerősebb();
            if(legerosebb is Parabokor)
            {
                Console.WriteLine("Legerősebb életben maradt egyed: Parabokor, " + legerosebb.név + ", Tápanyag: " + legerosebb.tápanyag);
            }
            if (legerosebb is Puffancs)
            {
                Console.WriteLine("Legerősebb életben maradt egyed: Puffancs, " + legerosebb.név + ", Tápanyag: " + legerosebb.tápanyag);
            }
            if (legerosebb is Deltafa)
            {
                Console.WriteLine("Legerősebb életben maradt egyed: Deltafa, " + legerosebb.név + ", Tápanyag: " + legerosebb.tápanyag);
            }

        }
    }
}

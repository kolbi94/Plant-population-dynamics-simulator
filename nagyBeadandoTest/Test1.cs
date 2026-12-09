using nagybeadando;

namespace nagyBeadandoTest
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void NullaNoveny()
        {
            Bolygó b = new Bolygó();
            Sugárzás eredmeny = b.SugárzásKsz();
            Assert.IsTrue(eredmeny is Normal);
        }
        [TestMethod]
        public void EgyNoveny()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Feri", 5);
            b.növények.Add(p);
            Sugárzás eredmeny = b.SugárzásKsz();
            Assert.IsTrue(eredmeny is Alfa);
        }

        [TestMethod]
        public void Halottnoveny()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Feri", 5);
            b.növények.Add(p);
            b.ÚjNap();
            b.ÚjNap();
            b.ÚjNap();
            b.ÚjNap();
            b.ÚjNap();
            Sugárzás eredmeny = b.SugárzásKsz();
            Assert.IsTrue(eredmeny is Normal);

        }
        [TestMethod]
        public void CsakEloIgeny()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Feri", 9);
            Deltafa d = new Deltafa("Jani", 4);

            b.növények.Add(p); b.növények.Add(d);
            Alfa alfa = new Alfa(b);
            alfa.Alkalmaz();

            Sugárzás eredmeny = b.SugárzásKsz();

            Assert.IsTrue(eredmeny is Delta);

        }
        [TestMethod]
        public void SugarzasNovenyekre()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Feri", 7);
            b.növények.Add(p);
            Sugárzás alfa = new Alfa(b);
            alfa.Alkalmaz();
            Assert.AreEqual(9, p.tápanyag);
        }
        [TestMethod]
        public void HalottNovenySugarzas()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Feri", 9);
            b.növények.Add(p);
            Sugárzás alfa = new Alfa(b);
            alfa.Alkalmaz();
            Assert.AreEqual(11, p.tápanyag);
            b.SugárzásKsz();
            alfa.Alkalmaz();
            Assert.AreEqual(0, p.tápanyag);
        }
        [TestMethod]
        public void Eletkepesseg()
        {
            Bolygó b = new Bolygó();
            Parabokor p = new Parabokor("Bokor", 1);
            b.növények.Add(p);
            Sugárzás normal = new Normal(b);
            normal.Alkalmaz();
            Assert.AreEqual(0, p.tápanyag);
            b.SugárzásKsz();
            Assert.IsFalse(p.él);
        }
        [TestMethod]
        public void Puffancseletkepesseg()
        {
            Bolygó b = new Bolygó();
            Puffancs p = new Puffancs("Bokor", 9);
            b.növények.Add(p);
            Sugárzás alfa = new Alfa(b);
            alfa.Alkalmaz();
            Assert.AreEqual(11, p.tápanyag);
            b.SugárzásKsz();
            Assert.IsFalse(p.él);
        }
    }
}

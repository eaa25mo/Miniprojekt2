using static shared.Util;
namespace ordination_test;

using shared.Model;

[TestClass]
public class DagligFastTest
{

    [TestMethod]
    public void DoegnDosisSumAfAlle()
    {
        
        DagligFast df = new DagligFast(DateTime.Now,DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 1,
            middagAntal: 1,
            aftenAntal: 1,
            natAntal: 1
            );

        Assert.AreEqual(4, df.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisKunMorgen()
    {

        DagligFast df = new DagligFast(DateTime.Now, DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 2,
            middagAntal: 0,
            aftenAntal: 0,
            natAntal: 0
            );

        Assert.AreEqual(2, df.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisKunMiddag()
    {

        DagligFast df = new DagligFast(DateTime.Now, DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 0,
            middagAntal: 2,
            aftenAntal: 0,
            natAntal: 0
            );

        Assert.AreEqual(2, df.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisKunAften()
    {

        DagligFast df = new DagligFast(DateTime.Now, DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 0,
            middagAntal: 0,
            aftenAntal: 2,
            natAntal: 0
            );

        Assert.AreEqual(2, df.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisKunNat()
    {

        DagligFast df = new DagligFast(DateTime.Now, DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 0,
            middagAntal: 0,
            aftenAntal: 0,
            natAntal: 2
            );

        Assert.AreEqual(2, df.doegnDosis());
    }
    [TestMethod]
    public void doegnDosisDecimalTest()
    {

        DagligFast df = new DagligFast(DateTime.Now, DateTime.Now.AddDays(1), new Laegemiddel(),
            morgenAntal: 0.5,
            middagAntal: 0.4,
            aftenAntal: 0.3,
            natAntal: 0.2
            );

        Assert.AreEqual(1.4, df.doegnDosis());
    }


};
[TestClass]
public class DagligSkaeTest
{
    [TestMethod]
    public void DoegnDosisToDoser()
    {
        List<Dosis> doser = new List<Dosis>();
        doser.Add(new Dosis(DateTime.Now, 1));
        doser.Add(new Dosis(DateTime.Now, 2));

        Laegemiddel lm = new Laegemiddel("name", 0.5,1,2, "2");

        DagligSkæv ds = new DagligSkæv(
            DateTime.Now, DateTime.Now.AddDays(1), lm, doser.ToArray()
            );

        Assert.AreEqual(3.0, ds.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisIngenDoser()
    {
        List<Dosis> doser = new List<Dosis>();
        
        Laegemiddel lm = new Laegemiddel("name", 0.5, 1, 2, "2");

        DagligSkæv ds = new DagligSkæv(
            DateTime.Now, DateTime.Now.AddDays(1), lm, doser.ToArray()
            );

        Assert.AreEqual(0.0, ds.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosis1Dose()
    {
        List<Dosis> doser = new List<Dosis>();
        doser.Add(new Dosis(DateTime.Now, 3));

        Laegemiddel lm = new Laegemiddel("name", 0.5, 1, 2, "2");

        DagligSkæv ds = new DagligSkæv(
            DateTime.Now, DateTime.Now.AddDays(1), lm, doser.ToArray()
            );

        Assert.AreEqual(3.0, ds.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisNulDoser()
    {
        List<Dosis> doser = new List<Dosis>();
        doser.Add(new Dosis(DateTime.Now, 0));
        doser.Add(new Dosis(DateTime.Now, 0));

        Laegemiddel lm = new Laegemiddel("name", 0.5, 1, 2, "2");

        DagligSkæv ds = new DagligSkæv(
            DateTime.Now, DateTime.Now.AddDays(1), lm, doser.ToArray()
            );

        Assert.AreEqual(0.0, ds.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisDecimalDoser()
    {
        List<Dosis> doser = new List<Dosis>() {
        new Dosis(DateTime.Now, 0.6),
        new Dosis(DateTime.Now.AddHours(1), 1.2)
        };

        Laegemiddel lm = new Laegemiddel("name", 0.5, 1, 2, "2");

        DagligSkæv ds = new DagligSkæv(
            DateTime.Now, DateTime.Now.AddDays(1), lm, doser.ToArray()
            );

        Assert.AreEqual(1.8, ds.doegnDosis(), 0.0000001);
    }
}
public class PnTest
{
    [TestMethod]
    public void GivDosisGivetFørStartDato()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2)
        };

        Dato d = new Dato() 
        { 
            dato = DateTime.Now.AddDays(-1)
        };
        Assert.AreEqual(0, pn.dates.Count);
        Assert.AreEqual(false, pn.givDosis(d));
        Assert.AreEqual(0, pn.dates.Count);
    }
    [TestMethod]
    public void GivDosisGivetPåStartDato()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2)
        };

        Dato d = new Dato()
        {
            dato = DateTime.Now
        };
        Assert.AreEqual(0, pn.dates.Count);
        Assert.AreEqual(true, pn.givDosis(d));
        Assert.AreEqual(1, pn.dates.Count);
    }
    [TestMethod]
    public void GivDosisGivetMellemStartDatoOgSlutDato()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2)
        };

        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(1)
        };
        Assert.AreEqual(0, pn.dates.Count);
        Assert.AreEqual(true, pn.givDosis(d));
        Assert.AreEqual(1, pn.dates.Count);
    }
    [TestMethod]
    public void GivDosisGivetPåSlutDato()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2)
        };

        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(2)
        };
        Assert.AreEqual(0, pn.dates.Count);
        Assert.AreEqual(true, pn.givDosis(d));
        Assert.AreEqual(1, pn.dates.Count);
    }
    [TestMethod]
    public void givDosisGivetEfterSlut()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2)
        };

        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(2)
        };
        Assert.AreEqual(0, pn.dates.Count);
        Assert.AreEqual(false, pn.givDosis(d));
        Assert.AreEqual(0, pn.dates.Count);
    }
    [TestMethod]
    public void DoegnDosisIngenDoser()
    {

        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2),
            antalEnheder = 3,
            dates = new List<Dato>()
        };

        Assert.AreEqual(0, pn.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisEnDosis()
    {
        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(1)
        };
        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2),
            antalEnheder = 3,
            dates = new List<Dato>() {d}
        };

        Assert.AreEqual(1.0, pn.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosis2Doser()
    {
        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(1)
        };
        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(2),
            antalEnheder = 3,
            dates = new List<Dato>() { d,d }
        };

        Assert.AreEqual(2.0, pn.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosis1DagsOrdination()
    {
        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(1)
        };
        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now,
            antalEnheder = 3,
            dates = new List<Dato>() { d, d }
        };

        Assert.AreEqual(6.0, pn.doegnDosis());
    }
    [TestMethod]
    public void DoegnDosisFlereDagsOrdination()
    {
        Dato d = new Dato()
        {
            dato = DateTime.Now.AddDays(1)
        };
        PN pn = new PN()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(3),
            antalEnheder = 3,
            dates = new List<Dato>() { d, d }
        };

        Assert.AreEqual(2.0, pn.doegnDosis());
    }
}
public class OrdinationTest
{
    [TestMethod]
    public void AntalDage1Dag()
    {

        Ordination o = new DagligSkæv()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(1)
        };

        Assert.AreEqual(1, o.antalDage());
    }
    [TestMethod]
    public void AntalDage7Dag()
    {

        Ordination o = new DagligSkæv()
        {
            startDen = DateTime.Now,
            slutDen = DateTime.Now.AddDays(7)
        };

        Assert.AreEqual(7, o.antalDage());
    }
}
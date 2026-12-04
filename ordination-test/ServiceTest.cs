namespace ordination_test;

using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Service;
using shared.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

[TestClass]
public class ServiceTest
{
    private OrdinationContext context;
    private DataService service;

    [TestInitialize]
    public void SetupBeforeEachTest()
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrdinationContext>();
        optionsBuilder.UseInMemoryDatabase(databaseName: "test-database");
        context = new OrdinationContext(optionsBuilder.Options);
        context.Database.EnsureDeleted(); // tilføjet fikser at alle test kan køres på engang uden problemmer (der var en race condition)
        service = new DataService(context);
        service.SeedData();
    }

    [TestMethod]
    public void PatientsExist()
    {
        Assert.IsNotNull(service.GetPatienter());
    }



    [TestMethod]
    public void OpretPN()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(4, service.GetPNs().Count());

        service.OpretPN(patient.PatientId, lm.LaegemiddelId,
            2, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(5, service.GetPNs().Count());
    }

    [TestMethod]
    public void OpretPNAntalNul()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(4, service.GetPNs().Count());

        service.OpretPN(patient.PatientId, lm.LaegemiddelId,
            0, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(5, service.GetPNs().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretPNPatientFindesIkke
()
    {
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(4, service.GetPNs().Count());

        service.OpretPN(-1, lm.LaegemiddelId,
            2, DateTime.Now, DateTime.Now.AddDays(3));
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretPNLaegemiddelFindesIkke
()
    {
        Patient patient = service.GetPatienter().First();
        Assert.AreEqual(4, service.GetPNs().Count());

        service.OpretPN(patient.PatientId, -1,
            2, DateTime.Now, DateTime.Now.AddDays(3));
    }

    [TestMethod]
    public void OpretPNSammedag()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(4, service.GetPNs().Count());

        service.OpretPN(patient.PatientId, lm.LaegemiddelId,
            0, DateTime.Now, DateTime.Now);

        Assert.AreEqual(5, service.GetPNs().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]

    public void OpretSlutdatoFoerStartdato()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(4, service.GetPNs().Count());
        service.OpretPN(patient.PatientId, lm.LaegemiddelId,
            0, DateTime.Now.AddDays(1), DateTime.Now);

        Assert.AreEqual(5, service.GetPNs().Count());
    }

    [TestMethod]
    public void OpretDagligFast()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 0;
        double anatalMiddag = 2;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastIngenEnhedTilføjet()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 0;
        double anatalMiddag = 0;
        double anatalAften = 0;
        double anatalNat = 0;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    public void OpretDagligFastAntalMorgen1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 0;
        double anatalAften = 0;
        double anatalNat = 0;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }

    [TestMethod]
    public void OpretDagligFastAntalMiddag1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 0;
        double anatalMiddag = 1;
        double anatalAften = 0;
        double anatalNat = 0;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }
    [TestMethod]
    public void OpretDagligFastAntalAften1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 0;
        double anatalMiddag = 0;
        double anatalAften = 1;
        double anatalNat = 0;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }
    [TestMethod]
    public void OpretDagligFastAntalNat1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 0;
        double anatalMiddag = 0;
        double anatalAften = 0;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastAntalMorgen_1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = -1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastAntalMiddag_1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = -1;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastAntalAften_1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = -1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastAntalNat_1()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = -1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretDagligFastPatientFindesIkke()
    {
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(-1, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretDagligFastAntalLaegemiddelFindesIkke()
    {
        Patient patient = service.GetPatienter().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, -1,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now, DateTime.Now.AddDays(3));

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastSlutdatoFørStartdato()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = 1;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, DateTime.Now.AddDays(1), DateTime.Now);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligFastslutdatoSammedagSomStartdato()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        double antalMorgen = 1;
        double anatalMiddag = 1;
        double anatalAften = 1;
        double anatalNat = 1;

        DateTime dt = DateTime.Now;

        service.OpretDagligFast(patient.PatientId, lm.LaegemiddelId,
            antalMorgen, anatalMiddag, anatalAften, anatalNat, dt, dt);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }


    [TestMethod]
    public void OpretDagligSkaev()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());


        Dosis d1 = new Dosis(DateTime.Now, 4);
        Dosis[] ds = new Dosis[1];

        service.OpretDagligSkaev(patient.PatientId, lm.LaegemiddelId,
            ds, DateTime.Now, DateTime.Now);

        Assert.AreEqual(2, service.GetDagligSkæve().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligSkaevIngenDosisTilføjet()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());

        Dosis[] ds = new Dosis[0];

        service.OpretDagligSkaev(patient.PatientId, lm.LaegemiddelId,
            ds, DateTime.Now, DateTime.Now.AddDays(1));

        Assert.AreEqual(1, service.GetDagligSkæve().Count());
    }
    [TestMethod]
    public void OpretDagligSkaev2Tosis()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());

        Dosis[] ds = new Dosis[2];
        ds[0] = new Dosis(DateTime.Now, 3);
        ds[1] = new Dosis(DateTime.Now, 3);

        service.OpretDagligSkaev(patient.PatientId, lm.LaegemiddelId,
            ds, DateTime.Now, DateTime.Now.AddDays(1));

        Assert.AreEqual(2, service.GetDagligSkæve().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretDagligSkaevPatientFindesIkke()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());

        Dosis[] ds = new Dosis[2];
        ds[0] = new Dosis(DateTime.Now, 3);
        ds[1] = new Dosis(DateTime.Now, 3);

        service.OpretDagligSkaev(-1, lm.LaegemiddelId,
            ds, DateTime.Now, DateTime.Now.AddDays(1));

        Assert.AreEqual(2, service.GetDagligSkæve().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void OpretDagligSkaevLaegemiddelFindesIkke()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligFaste().Count());

        Dosis[] ds = new Dosis[2];
        ds[0] = new Dosis(DateTime.Now, 3);
        ds[1] = new Dosis(DateTime.Now, 3);

        service.OpretDagligSkaev(patient.PatientId, -1,
            ds, DateTime.Now, DateTime.Now.AddDays(1));

        Assert.AreEqual(2, service.GetDagligFaste().Count());
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligSkaevSlutdatoFoerStartdato()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());

        Dosis[] ds = new Dosis[2];
        ds[0] = new Dosis(DateTime.Now, 3);
        ds[1] = new Dosis(DateTime.Now, 3);

        service.OpretDagligSkaev(patient.PatientId, lm.LaegemiddelId,
            ds, DateTime.Now, DateTime.Now.AddDays(-1));

        Assert.AreEqual(2, service.GetDagligSkæve().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void OpretDagligSkaevSlutdatoSammedagSomStartdato()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        Assert.AreEqual(1, service.GetDagligSkæve().Count());

        Dosis[] ds = new Dosis[2];
        ds[0] = new Dosis(DateTime.Now, 3);
        ds[1] = new Dosis(DateTime.Now, 3);

        DateTime dt = DateTime.Now; 
        service.OpretDagligSkaev(patient.PatientId, lm.LaegemiddelId,
            ds, dt, dt);

        Assert.AreEqual(2, service.GetDagligSkæve().Count());
    }
    [TestMethod]
    public void AnvendOrdination()
    {
        PN pn = service.GetPNs().First();
        DateTime startdato = pn.startDen;
        DateTime slutdato = pn.startDen;

        Dato d = new Dato
        {
            dato = startdato.AddDays(1)
        };

        Assert.AreEqual(0, pn.samletDosis());

        service.AnvendOrdination(pn.OrdinationId,d);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void AnvendOdinationFindesIkke()
    {
        PN pn = service.GetPNs().First();
        DateTime startdato = pn.startDen;
        DateTime slutdato = pn.startDen;

        Dato d = new Dato
        {
            dato = startdato.AddDays(1)
        };

        Assert.AreEqual(0, pn.samletDosis());

        service.AnvendOrdination(-1, d);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void AnvendOrdinationOdinationErAfForkertType()
    {
        DagligFast df = service.GetDagligFaste().First();
        DateTime startdato = df.startDen;
        DateTime slutdato = df.startDen;

        Dato d = new Dato
        {
            dato = startdato.AddDays(1)
        };

        Assert.AreEqual(6, df.samletDosis());

        service.AnvendOrdination(df.OrdinationId, d);

        Assert.AreEqual(6, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public void AnvendOrdinationDatofoerStartdato()
    {
        PN pn = service.GetPNs().First();
        DateTime startdato = pn.startDen;
        DateTime slutdato = pn.startDen;

        Dato d = new Dato
        {
            dato = startdato.AddDays(-1)
        };

        Assert.AreEqual(0, pn.samletDosis());

        service.AnvendOrdination(pn.OrdinationId, d);

        Assert.AreEqual(0, service.GetDagligFaste().Count());
    }
    [TestMethod]
    public void AnvendOrdinationDatoErSammeDagSomStartDato()
    {
        PN pn = service.GetPNs().First();
        DateTime startdato = pn.startDen;
        DateTime slutdato = pn.startDen;

        Dato d = new Dato
        {
            dato = startdato
        };

        Assert.AreEqual(0, pn.samletDosis());

        service.AnvendOrdination(pn.OrdinationId, d);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }
    [TestMethod]
    public void AnvendOrdinationDatoErSammeDagSomSlutDato()
    {
        PN pn = service.GetPNs().First();
        DateTime startdato = pn.startDen;
        DateTime slutdato = pn.startDen;

        Dato d = new Dato
        {
            dato = slutdato
        };

        Assert.AreEqual(0, pn.samletDosis());

        service.AnvendOrdination(pn.OrdinationId, d);

        Assert.AreEqual(1, service.GetDagligFaste().Count());
    }
    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void GetAnbefaletDosisPerDøgnPatientenFindesIkke()
    {
        Patient p = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(-1, lm.LaegemiddelId);

    }
    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void GetAnbefaletDosisPerDøgnLaegemidleFindesIkke()
    {
        Patient p = service.GetPatienter().First();
        Laegemiddel lm = service.GetLaegemidler().First();

        service.GetAnbefaletDosisPerDøgn(p.PatientId, -1);

        Assert.AreEqual(3, service.GetDagligFaste().Count());
    }
    [TestMethod]
    public void GetAnbefaletDosisPerDøgnVaegt24AnbefaletDosis()
    {

        Patient p = new Patient("123412-1123", "HansOle jakobson", 24);
        context.Patienter.Add(p);

        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(p.PatientId, lm.LaegemiddelId);

        Assert.AreEqual(lm.enhedPrKgPrDoegnLet * p.vaegt, realoutput);
    }
    [TestMethod]
    public void GetAnbefaletDosisPerDøgnVaegt25AnbefaletDosis()
    {

        Patient p = new Patient("123412-1123", "HansOle jakobson", 25);
        context.Patienter.Add(p);

        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(p.PatientId, lm.LaegemiddelId);

        Assert.AreEqual(lm.enhedPrKgPrDoegnNormal * p.vaegt, realoutput);
    }
    [TestMethod]
    public void GetAnbefaletDosisPerDøgnVaegt50AnbefaletDosis()
    {

        Patient p = new Patient("123412-1123", "HansOle jakobson", 50);
        context.Patienter.Add(p);

        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(p.PatientId, lm.LaegemiddelId);

        Assert.AreEqual(lm.enhedPrKgPrDoegnNormal * p.vaegt, realoutput);
    }
    [TestMethod]
    public void GetAnbefaletDosisPerDøgnVaegt120AnbefaletDosis()
    {

        Patient p = new Patient("123412-1123", "HansOle jakobson", 120);
        context.Patienter.Add(p);

        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(p.PatientId, lm.LaegemiddelId);

        Assert.AreEqual(lm.enhedPrKgPrDoegnNormal * p.vaegt, realoutput);
    }
    [TestMethod]
    public void GetAnbefaletDosisPerDøgnVaegt121AnbefaletDosis()
    {

        Patient p = new Patient("123412-1123", "HansOle jakobson", 121);
        context.Patienter.Add(p);

        Laegemiddel lm = service.GetLaegemidler().First();

        double realoutput = service.GetAnbefaletDosisPerDøgn(p.PatientId, lm.LaegemiddelId);

        Assert.AreEqual(lm.enhedPrKgPrDoegnTung * p.vaegt, realoutput);
    }
}
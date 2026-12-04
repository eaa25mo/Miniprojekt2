using Microsoft.EntityFrameworkCore;
using System.Text.Json;

using shared.Model;
using static shared.Util;
using Data;
using System.Runtime.Intrinsics.Arm;

namespace Service;

public class DataService
{
    private OrdinationContext db { get; }

    public DataService(OrdinationContext db) {
        this.db = db;
    }

    /// <summary>
    /// Seeder noget nyt data i databasen, hvis det er nødvendigt.
    /// </summary>
    public void SeedData() {

        // Patients
        Patient[] patients = new Patient[5];
        patients[0] = db.Patienter.FirstOrDefault()!;

        if (patients[0] == null)
        {
            patients[0] = new Patient("121256-0512", "Jane Jensen", 63.4);
            patients[1] = new Patient("070985-1153", "Finn Madsen", 83.2);
            patients[2] = new Patient("050972-1233", "Hans Jørgensen", 89.4);
            patients[3] = new Patient("011064-1522", "Ulla Nielsen", 59.9);
            patients[4] = new Patient("123456-1234", "Ib Hansen", 87.7);

            db.Patienter.Add(patients[0]);
            db.Patienter.Add(patients[1]);
            db.Patienter.Add(patients[2]);
            db.Patienter.Add(patients[3]);
            db.Patienter.Add(patients[4]);
            db.SaveChanges();
        }

        Laegemiddel[] laegemiddler = new Laegemiddel[5];
        laegemiddler[0] = db.Laegemiddler.FirstOrDefault()!;
        if (laegemiddler[0] == null)
        {
            laegemiddler[0] = new Laegemiddel("Acetylsalicylsyre", 0.1, 0.15, 0.16, "Styk");
            laegemiddler[1] = new Laegemiddel("Paracetamol", 1, 1.5, 2, "Ml");
            laegemiddler[2] = new Laegemiddel("Fucidin", 0.025, 0.025, 0.025, "Styk");
            laegemiddler[3] = new Laegemiddel("Methotrexat", 0.01, 0.015, 0.02, "Styk");
            laegemiddler[4] = new Laegemiddel("Prednisolon", 0.1, 0.15, 0.2, "Styk");

            db.Laegemiddler.Add(laegemiddler[0]);
            db.Laegemiddler.Add(laegemiddler[1]);
            db.Laegemiddler.Add(laegemiddler[2]);
            db.Laegemiddler.Add(laegemiddler[3]);
            db.Laegemiddler.Add(laegemiddler[4]);

            db.SaveChanges();
        }

        Ordination[] ordinationer = new Ordination[6];
        ordinationer[0] = db.Ordinationer.FirstOrDefault()!;
        if (ordinationer[0] == null) {
            Laegemiddel[] lm = db.Laegemiddler.ToArray();
            Patient[] p = db.Patienter.ToArray();

			ordinationer[0] = new PN(new DateTime(2026, 11, 1), new DateTime(2026, 11, 12), 123, lm[1]);
			ordinationer[1] = new PN(new DateTime(2026, 11, 12), new DateTime(2026, 11, 14), 3, lm[0]);
			ordinationer[2] = new PN(new DateTime(2026, 11, 20), new DateTime(2026, 11, 25), 5, lm[2]);
			ordinationer[3] = new PN(new DateTime(2026, 11, 1), new DateTime(2026, 11, 12), 123, lm[1]);
			ordinationer[4] = new DagligFast(new DateTime(2026, 11, 10), new DateTime(2026, 11, 12), lm[1], 2, 0, 1, 0);
			ordinationer[5] = new DagligSkæv(new DateTime(2026, 11, 23), new DateTime(2026, 11, 24), lm[2]);
            
            ((DagligSkæv) ordinationer[5]).doser = new Dosis[] { 
                new Dosis(CreateTimeOnly(12, 0, 0), 0.5),
                new Dosis(CreateTimeOnly(12, 40, 0), 1),
                new Dosis(CreateTimeOnly(16, 0, 0), 2.5),
                new Dosis(CreateTimeOnly(18, 45, 0), 3)        
            }.ToList();
            

            db.Ordinationer.Add(ordinationer[0]);
            db.Ordinationer.Add(ordinationer[1]);
            db.Ordinationer.Add(ordinationer[2]);
            db.Ordinationer.Add(ordinationer[3]);
            db.Ordinationer.Add(ordinationer[4]);
            db.Ordinationer.Add(ordinationer[5]);

            db.SaveChanges();

            p[0].ordinationer.Add(ordinationer[0]);
            p[0].ordinationer.Add(ordinationer[1]);
            p[2].ordinationer.Add(ordinationer[2]);
            p[3].ordinationer.Add(ordinationer[3]);
            p[1].ordinationer.Add(ordinationer[4]);
            p[1].ordinationer.Add(ordinationer[5]);

            db.SaveChanges();
        }
    }

    
    public List<PN> GetPNs() {
        return db.PNs.Include(o => o.laegemiddel).Include(o => o.dates).ToList();
    }

    public List<DagligFast> GetDagligFaste() {
        return db.DagligFaste
            .Include(o => o.laegemiddel)
            .Include(o => o.MorgenDosis)
            .Include(o => o.MiddagDosis)
            .Include(o => o.AftenDosis)            
            .Include(o => o.NatDosis)            
            .ToList();
    }

    public List<DagligSkæv> GetDagligSkæve() {
        return db.DagligSkæve
            .Include(o => o.laegemiddel)
            .Include(o => o.doser)
            .ToList();
    }

    public List<Patient> GetPatienter() {
        return db.Patienter.Include(p => p.ordinationer).ToList();
    }

    public List<Laegemiddel> GetLaegemidler() {
        return db.Laegemiddler.ToList();
    }

    public PN OpretPN(int patientId, int laegemiddelId, double antal, DateTime startDato, DateTime slutDato) {

        Patient? p = db.Patienter.Find(patientId);
        if (p == null)
        {
            throw new KeyNotFoundException("patienten kunne ikke findes i db");
        }
        Laegemiddel? lm = db.Laegemiddler.Find(laegemiddelId);
        if (lm == null)
        {
            throw new KeyNotFoundException("laegemiddle kunne ikke findes i db");
        }

        if(slutDato < startDato) 
        {
            throw new Exception("fejl startdato er efter slutdato");
        }

        PN pn = new PN(startDato, slutDato, antal, lm);

        
        db.Ordinationer.Add(pn);
        p.ordinationer.Add(pn);

        db.SaveChanges();

        return pn;
    }

    public DagligFast OpretDagligFast(int patientId, int laegemiddelId, 
        double antalMorgen, double antalMiddag, double antalAften, double antalNat, 
        DateTime startDato, DateTime slutDato) {

        if(slutDato <= startDato) 
        {
            throw new Exception("fejl slut datoen skal være efter start datoen");
        }

        if (antalMorgen < 0)
        {
            throw new Exception("antal Morgen enheder skal være positiv");
        }
        if (antalMiddag < 0)
        {
            throw new Exception("antal Morgen enheder skal være positiv");
        }
        if (antalAften < 0)
        {
            throw new Exception("antal Morgen enheder skal være positiv");
        }
        if (antalNat < 0)
        {
            throw new Exception("antal Morgen enheder skal være positiv");
        }

        if (antalMorgen + antalMiddag + antalAften + antalNat < 1)
        {
            throw new Exception("antal total enheder skal være mindst 1");
        }

        Patient? p = db.Patienter.Find(patientId);
        if(p == null)
        {
            throw new KeyNotFoundException("patienten kunne ikke findes i db");
        }
        Laegemiddel? lm = db.Laegemiddler.Find(laegemiddelId);
        if (lm == null)
        {
            throw new KeyNotFoundException("laegemiddle kunne ikke findes i db");
        }

        DagligFast df = new DagligFast(startDato, slutDato, lm, 
            antalMorgen, antalMiddag, antalAften, antalAften);

        db.Ordinationer.Add(df);
        p.ordinationer.Add(df);

        db.SaveChanges();
        return df;
    }

    public DagligSkæv OpretDagligSkaev(int patientId, int laegemiddelId, Dosis[] doser, DateTime startDato, DateTime slutDato) {
        if(slutDato <= startDato) 
        {
            throw new Exception("slutdatoen skal være efter start datoen");
        }

        Patient? p = db.Patienter.Find(patientId);
        if (p == null)
        {
            throw new KeyNotFoundException("patienten kunne ikke findes i db");
        }
        Laegemiddel? lm = db.Laegemiddler.Find(laegemiddelId);
        if (lm == null)
        {
            throw new KeyNotFoundException("laegemiddle kunne ikke findes i db");
        }

        if(doser.Length == 0) 
        {
            throw new Exception("fejl der er ikke blevet tilføjejt en dosis");
        }

        DagligSkæv ds = new DagligSkæv(startDato, slutDato, lm);

        db.Ordinationer.Add(ds);
        p.ordinationer.Add(ds);

        db.SaveChanges();
        return ds;
    }

    public string AnvendOrdination(int id, Dato dato) {
        Ordination? o = db.Ordinationer.Find(id);
        if (o == null)
        {
            throw new KeyNotFoundException("fejl Ordinationen findes ikke i db");
        }
        if (o.getType() != "PN") 
        {
            throw new Exception("fejl Ordinationen er ikke givet, da ordination ikke af typen PN men var istedet af typen " + o.getType());
        }
        if(dato.dato < o.startDen) 
        {
            throw new Exception("fejl dato er før startdato");
        }
        if (dato.dato > o.slutDen)
        {
            throw new Exception("fejl dato er efter slutdato");
        }
        PN pn = (PN)o;
        pn.givDosis(dato);
        db.SaveChanges();
        return "Dosis blev givet den "+ dato.dato.ToString("yyyy-MM-dd HH:mm:ss");
    }

    /// <summary>
    /// Den anbefalede dosis for den pågældende patient, per døgn, hvor der skal tages hensyn til
	/// patientens vægt. Enheden afhænger af lægemidlet. Patient og lægemiddel må ikke være null.
    /// </summary>
    /// <param name="patient"></param>
    /// <param name="laegemiddel"></param>
    /// <returns></returns>
	public double GetAnbefaletDosisPerDøgn(int patientId, int laegemiddelId) {
        Patient? p = db.Patienter.Find(patientId);
        if (p == null) 
        {
            throw new KeyNotFoundException("patinted kunne ikke findes i db");
        }
        Laegemiddel? l = db.Laegemiddler.Find(laegemiddelId);
        if (l == null)
        {
            throw new KeyNotFoundException("laegemiddle kunne ikke findes i db");
        }
        if (p.vaegt < 25) return l.enhedPrKgPrDoegnLet * p.vaegt;
        if (p.vaegt <= 120) return l.enhedPrKgPrDoegnNormal * p.vaegt;
        return l.enhedPrKgPrDoegnTung * p.vaegt;
    }
    
}
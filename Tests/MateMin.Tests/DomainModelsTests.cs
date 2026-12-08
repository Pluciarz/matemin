using MateMin.Backend.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MateMin.Tests;

[TestClass]
public class DomainModelsTests
{
    [TestMethod]
    public void ObliczSredniaOcene_GdyBrakOcen_ZwracaZero()
    {
        var rozwiazanie = new Rozwiazanie
        {
            Id = 1,
            Tresc = "Rozwiązanie równania liniowego: x = 5"
        };

        var srednia = rozwiazanie.ObliczSredniaOcene();

        Assert.AreEqual(0.0, srednia);
    }

    [TestMethod]
    public void ObliczSredniaOcene_GdyDodanoOceny_ZwracaPoprawnaSrednia()
    {
        var rozwiazanie = new Rozwiazanie
        {
            Id = 1,
            Tresc = "Dowód twierdzenia Pitagorasa",
            Oceny = new List<Ocena>
            {
                new() { Id = 1, Wartosc = 4 },
                new() { Id = 2, Wartosc = 5 },
                new() { Id = 3, Wartosc = 3 }
            }
        };

        var srednia = rozwiazanie.ObliczSredniaOcene();

        Assert.AreEqual(4.0, srednia, 0.00001);
    }

    [TestMethod]
    public void ZatwierdzZadanie_ZmieniaStatusNaZatwierdzone()
    {
        var moderator = new Moderator { Id = 1 };
        var zadanie = new Zadanie
        {
            Id = 10,
            Tresc = "Oblicz całkę oznaczoną z funkcji f(x) = x^2 w przedziale [0, 1]."
        };

        moderator.ZatwierdzZadanie(zadanie);

        Assert.AreEqual(StatusZadania.ZATWIERDZONE, zadanie.Status);
    }

    [TestMethod]
    public void OdrzucZadanie_ZmieniaStatusNaOdrzucone()
    {
        var moderator = new Moderator { Id = 1 };
        var zadanie = new Zadanie
        {
            Id = 11,
            Tresc = "Niekompletna treść zadania"
        };

        moderator.OdrzucZadanie(zadanie);

        Assert.AreEqual(StatusZadania.ODRZUCONE, zadanie.Status);
    }

    [TestMethod]
    public void ZablokujUzytkownika_UstawiaFlageCzyZablokowanyNaTrue()
    {
        var moderator = new Moderator { Id = 1 };
        var uczen = new ZalogowanyUczen
        {
            Id = 2,
            CzyZablokowany = false
        };

        moderator.ZablokujUzytkownika(uczen);

        Assert.IsTrue(uczen.CzyZablokowany);
    }

    [TestMethod]
    public void DodajPoddzial_UstawiaRodzicaIDodajeDoKolekcjiPoddzialow()
    {
        var dzialGlowny = new Dzial
        {
            Id = 1,
            Nazwa = "Algebra",
            Poddzialy = new List<Dzial>()
        };
        var poddzial = new Dzial
        {
            Id = 2,
            Nazwa = "Wielomiany",
            Poddzialy = new List<Dzial>()
        };

        dzialGlowny.DodajPoddzial(poddzial);

        CollectionAssert.Contains(dzialGlowny.Poddzialy.ToList(), poddzial);
        Assert.AreSame(dzialGlowny, poddzial.Rodzic);
        Assert.AreEqual(dzialGlowny.Id, poddzial.RodzicId);
    }
}

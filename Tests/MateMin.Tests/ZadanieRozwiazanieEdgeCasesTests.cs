using MateMin.Backend.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MateMin.Tests;

[TestClass]
public class ZadanieRozwiazanieEdgeCasesTests
{
    [TestMethod]
    public void NoweZadanie_MaDomyslnyStatusOczekujace()
    {
        var zadanie = new Zadanie
        {
            Id = 20,
            Tresc = "Rozwiąż równanie kwadratowe x^2 - 5x + 6 = 0."
        };

        Assert.AreEqual(StatusZadania.OCZEKUJACE, zadanie.Status);
    }

    [TestMethod]
    public void ZmienStatus_AktualizujeStatusZadania()
    {
        var zadanie = new Zadanie
        {
            Id = 21,
            Tresc = "Wyznacz pochodną funkcji f(x) = sin(x) * cos(x)."
        };

        zadanie.ZmienStatus(StatusZadania.ZATWIERDZONE);
        Assert.AreEqual(StatusZadania.ZATWIERDZONE, zadanie.Status);

        zadanie.ZmienStatus(StatusZadania.ODRZUCONE);
        Assert.AreEqual(StatusZadania.ODRZUCONE, zadanie.Status);
    }

    [TestMethod]
    public void ObliczSredniaOcene_DlaRoznychOcen_ZwracaPoprawnaWartoscUlamkowa()
    {
        var rozwiazanie = new Rozwiazanie
        {
            Id = 3,
            Tresc = "Rozwiązanie układu równań metodą podstawiania",
            Oceny = new List<Ocena>
            {
                new() { Id = 1, Wartosc = 4 },
                new() { Id = 2, Wartosc = 5 }
            }
        };

        var srednia = rozwiazanie.ObliczSredniaOcene();

        Assert.AreEqual(4.5, srednia, 0.0001);
    }
}

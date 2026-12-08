using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class StockBajoTests : PruebaBase
{
    private static string NombreUnico() =>
        "Stock" + Guid.NewGuid().ToString("N").Substring(0, 8);

    private IWebElement CrearYObtenerCeldaCantidad(string cantidad)
    {
        IniciarSesion("admin", "Admin123");
        var nombre = NombreUnico();
        CrearProductoPorFormulario(nombre, "10", cantidad);

        return driver.FindElement(
            By.XPath($"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]/td[4]"));
    }

    private static IReadOnlyCollection<IWebElement> Alertas(IWebElement celda) =>
        celda.FindElements(By.CssSelector(".badge"));


    [Test]
    public void HU09_CaminoFeliz_CantidadBajaMuestraAlertaYColorRojo()
    {
        var celda = CrearYObtenerCeldaCantidad("3");

        Assert.That(Alertas(celda).Count, Is.EqualTo(1));
        Assert.That(celda.Text, Does.Contain("Stock bajo"));
        Assert.That(celda.GetDomAttribute("class"), Does.Contain("text-danger"));
    }


    [Test]
    public void HU09_Negativa_CantidadAltaNoMuestraAlerta()
    {
        var celda = CrearYObtenerCeldaCantidad("10");

        Assert.That(Alertas(celda).Count, Is.EqualTo(0));
        Assert.That(celda.Text, Is.EqualTo("10"));
        Assert.That(celda.GetDomAttribute("class") ?? "", Does.Not.Contain("text-danger"));
    }


    [Test]
    public void HU09_Limites_CantidadCeroMuestraAlerta()
    {
        var celda = CrearYObtenerCeldaCantidad("0");

        Assert.That(Alertas(celda).Count, Is.EqualTo(1));
    }

    [Test]
    public void HU09_Limites_CantidadCincoMuestraAlerta()
    {
        var celda = CrearYObtenerCeldaCantidad("5");

        Assert.That(Alertas(celda).Count, Is.EqualTo(1));
    }

    [Test]
    public void HU09_Limites_CantidadSeisNoMuestraAlerta()
    {
        var celda = CrearYObtenerCeldaCantidad("6");

        Assert.That(Alertas(celda).Count, Is.EqualTo(0));
        Assert.That(celda.Text, Is.EqualTo("6"));
    }
}
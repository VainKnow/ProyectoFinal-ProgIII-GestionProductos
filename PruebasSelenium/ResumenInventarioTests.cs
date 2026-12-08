using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class ResumenInventarioTests : PruebaBase
{
    private static string NombreUnico() =>
        "Resumen" + Guid.NewGuid().ToString("N").Substring(0, 8);

    private string Total() => driver.FindElement(By.Id("totalProductos")).Text;

    private string Valor() => driver.FindElement(By.Id("valorInventario")).Text;

    private void EliminarPorNombre(string nombre)
    {
        var fila = driver.FindElement(
            By.XPath($"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]"));
        ClicSeguro(fila.FindElement(By.CssSelector("a.btn-danger")));

        var confirmar = driver.FindElement(By.Id("btnConfirmarEliminar"));
        ClicSeguro(confirmar);
        EsperarCambioDePagina(confirmar);
    }


    [Test]
    public void HU10_CaminoFeliz_MuestraTotalYValorDelInventario()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();
        CrearProductoPorFormulario(NombreUnico(), "10.00", "3");
        CrearProductoPorFormulario(NombreUnico(), "25.50", "2");

        Assert.That(Total(), Is.EqualTo("2"));
        Assert.That(Valor(), Is.EqualTo("81.00"));
    }

    [Test]
    public void HU10_CaminoFeliz_SeActualizaAlEliminarUnProducto()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();
        var primero = NombreUnico();
        CrearProductoPorFormulario(primero, "10.00", "3");
        CrearProductoPorFormulario(NombreUnico(), "25.50", "2");

        EliminarPorNombre(primero);

        Assert.That(Total(), Is.EqualTo("1"));
        Assert.That(Valor(), Is.EqualTo("51.00"));
    }


    [Test]
    public void HU10_Negativa_BuscarNoCambiaElResumen()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();
        var primero = NombreUnico();
        CrearProductoPorFormulario(primero, "10.00", "3");
        CrearProductoPorFormulario(NombreUnico(), "25.50", "2");

        driver.Navigate().GoToUrl(UrlBase + "/Productos?Busqueda=" + primero);

        var filas = driver.FindElements(By.CssSelector("#tablaProductos tbody tr"));
        Assert.That(filas.Count, Is.EqualTo(1));
        Assert.That(Total(), Is.EqualTo("2"));
        Assert.That(Valor(), Is.EqualTo("81.00"));
    }


    [Test]
    public void HU10_Limites_ListaVaciaMuestraCeros()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();

        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        Assert.That(Total(), Is.EqualTo("0"));
        Assert.That(Valor(), Is.EqualTo("0.00"));
    }

    [Test]
    public void HU10_Limites_ValorGrandeSeFormateaConSeparadorDeMiles()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();
        CrearProductoPorFormulario(NombreUnico(), "1500.50", "2");

        Assert.That(Valor(), Is.EqualTo("3,001.00"));
    }
}
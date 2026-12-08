using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class BuscarProductoTests : PruebaBase
{
    private static string Sufijo() => Guid.NewGuid().ToString("N").Substring(0, 8);

    private void Buscar(string texto)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        var campo = driver.FindElement(By.Id("txtBusqueda"));
        campo.Clear();
        campo.SendKeys(texto);

        var boton = driver.FindElement(By.Id("btnBuscar"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    private string TextoTabla() =>
        driver.FindElement(By.Id("tablaProductos")).Text;


    [Test]
    public void HU07_CaminoFeliz_BuscaPorParteDelNombre()
    {
        IniciarSesion("admin", "Admin123");
        var laptop = "Laptop" + Sufijo();
        var mouse = "Mouse" + Sufijo();
        CrearProductoPorFormulario(laptop, "500", "10");
        CrearProductoPorFormulario(mouse, "20", "10");

        Buscar(laptop.Substring(3));

        Assert.That(TextoTabla(), Does.Contain(laptop));
        Assert.That(TextoTabla(), Does.Not.Contain(mouse));
    }

    [Test]
    public void HU07_CaminoFeliz_NoDistingueMayusculas()
    {
        IniciarSesion("admin", "Admin123");
        var laptop = "Laptop" + Sufijo();
        CrearProductoPorFormulario(laptop, "500", "10");

        Buscar(laptop.ToUpper());

        Assert.That(TextoTabla(), Does.Contain(laptop));
    }

    [Test]
    public void HU07_Negativa_SinCoincidenciasLaTablaQuedaVacia()
    {
        IniciarSesion("admin", "Admin123");

        Buscar("zzz" + Sufijo());

        var filas = driver.FindElements(By.CssSelector("#tablaProductos tbody tr"));
        Assert.That(filas.Count, Is.EqualTo(0));
    }


    [Test]
    public void HU07_Limites_LimpiarMuestraTodosLosProductos()
    {
        IniciarSesion("admin", "Admin123");
        var laptop = "Laptop" + Sufijo();
        var mouse = "Mouse" + Sufijo();
        CrearProductoPorFormulario(laptop, "500", "10");
        CrearProductoPorFormulario(mouse, "20", "10");

        Buscar(laptop);
        Assert.That(TextoTabla(), Does.Not.Contain(mouse));

        var limpiar = driver.FindElement(By.Id("btnLimpiar"));
        limpiar.Click();
        EsperarCambioDePagina(limpiar);

        Assert.That(TextoTabla(), Does.Contain(laptop));
        Assert.That(TextoTabla(), Does.Contain(mouse));
    }
}
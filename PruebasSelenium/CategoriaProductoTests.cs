using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class CategoriaProductoTests : PruebaBase
{
    private static string NombreUnico() =>
        "Articulo" + Guid.NewGuid().ToString("N").Substring(0, 8);

    private void SeleccionarCategoria(string categoria)
    {
        driver.FindElement(
            By.XPath($"//select[@id='Categoria']/option[@value='{categoria}']")).Click();
    }

    private IWebElement Fila(string nombre) =>
        driver.FindElement(
            By.XPath($"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]"));

    private void CrearConCategoria(string nombre, string categoria)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos/Create");

        var campoNombre = driver.FindElement(By.Id("Nombre"));
        campoNombre.Clear();
        campoNombre.SendKeys(nombre);

        var campoPrecio = driver.FindElement(By.Id("Precio"));
        campoPrecio.Clear();
        campoPrecio.SendKeys("50");

        var campoCantidad = driver.FindElement(By.Id("Cantidad"));
        campoCantidad.Clear();
        campoCantidad.SendKeys("10");

        SeleccionarCategoria(categoria);

        var boton = driver.FindElement(By.Id("btnGuardar"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    private void AbrirEdicion(string nombre)
    {
        var editar = Fila(nombre).FindElement(By.CssSelector("a.btn-primary"));
        ClicSeguro(editar);
        EsperarCambioDePagina(editar);
    }

    [Test]
    public void HU08_CaminoFeliz_CategoriaElegidaApareceEnLaTabla()
    {
        IniciarSesion("admin", "Admin123");
        var nombre = NombreUnico();

        CrearConCategoria(nombre, "Electrónica");

        var celdas = Fila(nombre).FindElements(By.TagName("td"));
        Assert.That(celdas[4].Text, Is.EqualTo("Electrónica"));
    }

    [Test]
    public void HU08_CaminoFeliz_EditarCambiaLaCategoria()
    {
        IniciarSesion("admin", "Admin123");
        var nombre = NombreUnico();
        CrearConCategoria(nombre, "General");

        AbrirEdicion(nombre);
        SeleccionarCategoria("Hogar");
        var guardar = driver.FindElement(By.Id("btnGuardar"));
        guardar.Click();
        EsperarCambioDePagina(guardar);

        var celdas = Fila(nombre).FindElements(By.TagName("td"));
        Assert.That(celdas[4].Text, Is.EqualTo("Hogar"));

        AbrirEdicion(nombre);
        var seleccionada = driver.FindElement(By.Id("Categoria")).GetDomProperty("value");
        Assert.That(seleccionada, Is.EqualTo("Hogar"));
    }


    [Test]
    public void HU08_Negativa_CancelarLaEdicionNoCambiaLaCategoria()
    {
        IniciarSesion("admin", "Admin123");
        var nombre = NombreUnico();
        CrearConCategoria(nombre, "General");

        AbrirEdicion(nombre);
        SeleccionarCategoria("Ropa");
        var cancelar = driver.FindElement(By.Id("btnCancelar"));
        ClicSeguro(cancelar);
        EsperarCambioDePagina(cancelar);

        var celdas = Fila(nombre).FindElements(By.TagName("td"));
        Assert.That(celdas[4].Text, Is.EqualTo("General"));
    }


    [Test]
    public void HU08_Limites_ProductoNuevoTraeGeneralPorDefecto()
    {
        IniciarSesion("admin", "Admin123");

        driver.Navigate().GoToUrl(UrlBase + "/Productos/Create");
        var seleccionada = driver.FindElement(By.Id("Categoria")).GetDomProperty("value");

        Assert.That(seleccionada, Is.EqualTo("General"));
    }

    [Test]
    public void HU08_Limites_ListaOfreceExactamenteCincoCategorias()
    {
        IniciarSesion("admin", "Admin123");

        driver.Navigate().GoToUrl(UrlBase + "/Productos/Create");
        var opciones = driver.FindElements(By.CssSelector("#Categoria option"))
            .Select(o => o.Text)
            .ToList();

        Assert.That(opciones, Is.EqualTo(
            new[] { "General", "Electrónica", "Hogar", "Ropa", "Alimentos" }));
    }
}
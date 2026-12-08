using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class CerrarSesionTests : PruebaBase
{
    private static By BotonCerrarSesion =>
        By.XPath("//button[normalize-space()='Cerrar sesión']");


    [Test]
    public void HU06_CaminoFeliz_CerrarSesionVuelveAlLogin()
    {
        IniciarSesion("admin", "Admin123");

        var boton = driver.FindElement(BotonCerrarSesion);
        boton.Click();
        EsperarCambioDePagina(boton);

        Assert.That(driver.Url, Does.Contain("/Login"));
    }


    [Test]
    public void HU06_Negativa_DespuesDeCerrarSesionProductosPideLogin()
    {
        IniciarSesion("admin", "Admin123");

        var boton = driver.FindElement(BotonCerrarSesion);
        boton.Click();
        EsperarCambioDePagina(boton);

        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        Assert.That(driver.Url, Does.Contain("/Login"));
    }


    [Test]
    public void HU06_Limites_SinSesionNoApareceElBoton()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Login");

        Assert.That(driver.FindElements(BotonCerrarSesion).Count, Is.EqualTo(0));
    }
}
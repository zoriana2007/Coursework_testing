using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class PlantDetailsTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string PlantUrl = BaseUrl + "/Plants/Details/1";
    private const string CartUrl = BaseUrl + "/Cart";

    public PlantDetailsTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відображення основної інформації про саджанець
    [Fact]
    public void PlantDetails_DisplaysPlantInformation()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        var page = wait.Until(d =>d.FindElement(By.TagName("main")));

        var image = page.FindElement(By.TagName("img"));

        Assert.Contains("Limelight", page.Text);
        Assert.Contains("Характеристики рослини", page.Text);
        Assert.Contains("Висота дорослої рослини", page.Text);
        Assert.Contains("Період цвітіння", page.Text);
        Assert.Contains("Морозостійкість", page.Text);
        Assert.Contains("350,00 грн", page.Text);
        Assert.True(image.Displayed);
        Assert.Contains("Відгуки покупців", page.Text);
    }

    // Перевірка додавання саджанця до кошика
    [Fact]
    public void PlantDetails_AddToCart()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(button).Click().Perform();

        driver.Navigate().GoToUrl(CartUrl);

        var cart = wait.Until(d =>d.FindElement(By.TagName("main")));
        var price =wait.Until(d=>d.FindElement(By.CssSelector("strong.fs-4.text-success")));

        Assert.Contains("Limelight", cart.Text);
        Assert.Equal("350,00 грн", price.Text.Trim());
    }

    // Перевірка додавання одного саджанця до кошика декілька разів
    [Fact]
    public void PlantDetails_AddSamePlantMultipleTimes()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        for (int i = 0; i < 2; i++)
        {
            var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

            new Actions(driver).MoveToElement(button).Click().Perform();

            if (i == 0)
            {
                driver.Navigate().GoToUrl(PlantUrl);
            }
        }

        driver.Navigate().GoToUrl(CartUrl);

        var quantity = wait.Until(d =>d.FindElement(By.Name("quantity")));
        var price =wait.Until(d=>d.FindElement(By.CssSelector("strong.fs-4.text-success")));

        Assert.Equal("2", quantity.GetAttribute("value"));
        Assert.Equal("700,00 грн", price.Text.Trim());
    }

    // Перевірка додавання різних саджанців до одного кошика
    [Fact]
    public void PlantDetails_AddDifferentPlantsToCart()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        var firstButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(firstButton).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/2");

        var secondButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(secondButton).Click().Perform();

        driver.Navigate().GoToUrl(CartUrl);

        var cart = wait.Until(d =>d.FindElement(By.TagName("main")));
        var quantity=wait.Until(d=>d.FindElement(By.CssSelector("body > div > main > div > div.row.g-4 > div.col-lg-4 > div > div > div.d-flex.justify-content-between.mb-3 > strong")));
        var price =wait.Until(d=>d.FindElement(By.CssSelector("strong.fs-4.text-success")));

        Assert.Contains("Limelight", cart.Text);
        Assert.Contains("Vanille Fraise", cart.Text);
        Assert.Equal("2", quantity.Text);
        Assert.Equal("770,00 грн", price.Text.Trim());
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class CatalogTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string CatalogUrl = "http://localhost:5033/Plants";

    public CatalogTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка успішного завантаження каталогу
    [Fact]
    public void Catalog_LoadsSuccessfully()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var heading = wait.Until(d => d.FindElement(By.TagName("h1")));
        var products = driver.FindElements(By.CssSelector("div.row.g-4 .card"));

        Assert.Equal("Каталог гортензій", heading.Text.Trim());
        Assert.Equal(11, products.Count);
        Assert.Contains("Знайдено товарів:", driver.PageSource);
    }

   // Перевірка відображення інформації про саджанці
    [Fact]
    public void Catalog_DisplaysPlantInformation()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var plant = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[4]/div[1]")));

        var card = plant.FindElement(By.ClassName("card"));
        var image = card.FindElement(By.TagName("img"));
        var details = card.FindElement(By.LinkText("Детальніше"));

        Assert.True(plant.Displayed);
        Assert.Contains("350,00 грн", card.Text);
        Assert.Contains("В наявності", card.Text);
        Assert.Equal("Limelight", image.GetAttribute("alt"));
        Assert.True(image.Displayed);
        Assert.True(details.Displayed);
    }

    // Перевірка пошуку рослини за назвою
    [Fact]
    public void Catalog_SearchByFullName_ReturnsMatchingPlant()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var search = driver.FindElement(By.Id("search"));
        search.SendKeys("Limelight");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.FindElements(By.CssSelector("div.row.g-4 .card")).Count == 1);

        var products = driver.FindElements(By.CssSelector("div.row.g-4 .card"));

        Assert.Contains("Limelight", products[0].Text);
    }

    // Перевірка пошуку неіснуючої рослини
    [Fact]
    public void Catalog_SearchNonExistingPlant_ShowsNoResults()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var search = driver.FindElement(By.Id("search"));
        search.SendKeys("Unknown");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        var message = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div[4]/h4")));

        Assert.True(message.Displayed);
        Assert.Empty(driver.FindElements(By.CssSelector("div.row.g-4 .card")));
        Assert.Equal("Саджанців не знайдено", message.Text);
    }

    // Перевірка скидання пошуку
    [Fact]
    public void Catalog_ResetSearch_ShowsAllPlants()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        driver.FindElement(By.Id("search")).SendKeys("Limelight");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.FindElements(By.CssSelector("div.row.g-4 .card")).Count == 1);

        var resetButton = driver.FindElement(By.LinkText("Скинути"));

        new Actions(driver).MoveToElement(resetButton).Click().Perform();

        wait.Until(d => d.FindElements(By.CssSelector("div.row.g-4 .card")).Count == 11);

        Assert.Equal(11, driver.FindElements(By.CssSelector("div.row.g-4 .card")).Count);
        Assert.Equal("", driver.FindElement(By.Id("search")).GetAttribute("value"));
    }

    // Перевірка фільтрації рослин за категорією
    [Fact]
    public void Catalog_FilterByCategory_ReturnsMatchingPlants()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var category = new SelectElement(driver.FindElement(By.Id("categoryId")));
        category.SelectByValue("2");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.FindElements(By.CssSelector("div.row.g-4 .card")).Count == 2);

        var products = driver.FindElements(By.CssSelector("div.row.g-4 .card"));

        Assert.Equal(2, products.Count);

        foreach (var product in products)
        {
            Assert.Contains("Деревоподібні гортензії", product.Text);
        }

        Assert.Equal("2", driver.FindElement(By.Id("categoryId")).GetAttribute("value"));
    }

    // Перевірка сортування рослин від дешевших до дорожчих
    [Fact]
    public void Catalog_SortByPriceAscending_ReturnsOrderedPlants()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var sort = new SelectElement(driver.FindElement(By.Id("sortOrder")));
        sort.SelectByValue("price_asc");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.Url.Contains("sortOrder=price_asc"));

        var names = driver.FindElements(By.CssSelector("div.row.g-4 .card-title")).Select(p => p.Text).ToList();

        Assert.Equal(new[]
        {
            "Annabelle",
            "Limelight",
            "Sundae Fraise",
            "Pinky Winky",
            "Incrediball",
            "Vanille Fraise",
            "Phantom",
            "Nikko Blue",
            "You & Me Together",
            "Endless Summer",
            "Schloss Wackerbarth"
        }, names);
    }

    // Перевірка сортування рослин за назвою
    [Fact]
    public void Catalog_SortByName_ReturnsAlphabeticalOrder()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var sort = new SelectElement(driver.FindElement(By.Id("sortOrder")));
        sort.SelectByValue("name");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.Url.Contains("sortOrder=name"));

        var names = driver.FindElements(By.CssSelector("div.row.g-4 .card-title")).Select(p => p.Text).ToList();

        Assert.Equal(new[]
        {
            "Annabelle",
            "Endless Summer",
            "Incrediball",
            "Limelight",
            "Nikko Blue",
            "Phantom",
            "Pinky Winky",
            "Schloss Wackerbarth",
            "Sundae Fraise",
            "Vanille Fraise",
            "You & Me Together"
        }, names);
    }

    // Перевірка одночасного використання пошуку, категорії та сортування
    [Fact]
    public void Catalog_SearchCategoryAndSort_ReturnsOrderedPlants()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        driver.FindElement(By.Id("search")).SendKeys("Fra");

        var category = new SelectElement(driver.FindElement(By.Id("categoryId")));
        category.SelectByValue("1");

        var sort = new SelectElement(driver.FindElement(By.Id("sortOrder")));
        sort.SelectByValue("price_asc");

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/form/div/div[4]/button"))).Click().Perform();

        wait.Until(d => d.FindElements(By.CssSelector("div.row.g-4 .card")).Count == 2);

        var names = driver.FindElements(By.CssSelector("div.row.g-4 .card-title")).Select(p => p.Text).ToList();

        Assert.Equal(new[] { "Sundae Fraise", "Vanille Fraise" }, names);
        Assert.Equal("Fra", driver.FindElement(By.Id("search")).GetAttribute("value"));
        Assert.Equal("1", driver.FindElement(By.Id("categoryId")).GetAttribute("value"));
        Assert.Equal("price_asc", driver.FindElement(By.Id("sortOrder")).GetAttribute("value"));
    }

    // Перевірка відкриття деталей рослини з каталогу
    [Fact]
    public void Catalog_OpenPlantDetails()
    {
        driver.Navigate().GoToUrl(CatalogUrl);

        var plant = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[4]/div[1]")));

        var card = plant.FindElement(By.ClassName("card"));
        var details = card.FindElement(By.LinkText("Детальніше"));

        string detailsUrl = details.GetAttribute("href");

        new Actions(driver).MoveToElement(details).Click().Perform();

        wait.Until(d => d.Url.Contains("/Plants/Details/1"));
        var name=wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/h1")));
        var characteristic=wait.Until(d=>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/h5")));

        Assert.Contains("/Plants/Details/1", driver.Url);
        Assert.Contains("/Plants", detailsUrl);
        Assert.Equal("Limelight", name.Text);
        Assert.Equal("Характеристики рослини", characteristic.Text);
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

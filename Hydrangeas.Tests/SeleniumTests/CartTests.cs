using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class CartTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";

    public CartTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відображення повідомлення порожнього кошика
    [Fact]
    public void Cart_EmptyCart_DisplaysMessage()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var heading=wait.Until(d =>d.FindElement(By.TagName("h1")));
        var message = wait.Until(d =>d.FindElement(By.TagName("h3")));

        Assert.Equal("Мій кошик", heading.Text);
        Assert.True(message.Displayed);
        Assert.Equal("Ваш кошик поки порожній", message.Text);
    }

    // Перевірка відображення доданого товару в кошику
    [Fact]
    public void Cart_AddPlant_DisplaysItem()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(button).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var plant = wait.Until(d =>d.FindElement(By.XPath("//*[contains(text(), 'Limelight')]")));

        Assert.True(plant.Displayed);
    }

    // Перевірка зміни кількості товару та загальної суми
    [Fact]
    public void Cart_UpdateQuantity_ChangesTotal()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/4");

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(button).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var quantityInput = wait.Until(d =>d.FindElement(By.Name("quantity")));
        new Actions(driver).Click(quantityInput).SendKeys(Keys.ArrowUp).SendKeys(Keys.ArrowUp).Perform();

        var quantity=wait.Until(d => d.FindElement(By.Name("quantity")).GetAttribute("value"));
        var total =wait.Until(d=>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[1]/div/div/div[1]/div[2]/div[2]/strong")));

        Assert.Equal("3", quantity);
        Assert.Equal("1500,00 грн", total.Text);
    }

    // Перевірка видалення конкретного товару з кошика
    [Fact]
    public void Cart_RemovePlant_RemovesItem()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var addButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(addButton).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/2");

        var secondButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(secondButton).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var removeButton = wait.Until(d =>d.FindElement(By.CssSelector("body > div > main > div > div.row.g-4 > div.col-lg-8 > div > div > div:nth-child(1) > div.col-8.col-md-9 > div:nth-child(1) > form > button")));

        new Actions(driver).MoveToElement(removeButton).Click().Perform();

        var quantity=wait.Until(d=>d.FindElement(By.CssSelector("body > div > main > div > div.row.g-4 > div.col-lg-4 > div > div > div.d-flex.justify-content-between.mb-3 > strong")));

        Assert.DoesNotContain("Limelight", driver.PageSource);
        Assert.Equal("1", quantity.Text);
    }

    // Перевірка очищення всіх товарів із кошика
    [Fact]
    public void Cart_Clear_RemovesAllItems()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var addButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(addButton).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/2");

        var secondButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(secondButton).Click().Perform();

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var clearButton = wait.Until(d =>d.FindElement(By.CssSelector("body > div > main > div > div.row.g-4 > div.col-lg-8 > div > div > div.d-flex.justify-content-between.pt-3 > form > button")));

        new Actions(driver).MoveToElement(clearButton).Click().Perform();

        var message = wait.Until(d =>d.FindElement(By.TagName("h3")));

        Assert.True(message.Displayed);
        Assert.Equal("Ваш кошик поки порожній", message.Text);
    }

    // Перевірка повернення з кошика до каталогу
    [Fact]
    public void Cart_ContinueShopping_OpensCatalog()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        var catalogLink = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div/a")));

        new Actions(driver).MoveToElement(catalogLink).Click().Perform();

        wait.Until(d => d.Url.Contains("/Plants"));

        Assert.Contains("/Plants", driver.Url);
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

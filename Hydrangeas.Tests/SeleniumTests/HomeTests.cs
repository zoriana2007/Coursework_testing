using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class HomeTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string HomeUrl = "http://localhost:5033/";

    public HomeTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка успішного завантаження головної сторінки
    [Fact]
    public void HomePage_LoadsSuccessfully()
    {
        driver.Navigate().GoToUrl(HomeUrl);

        var heading = wait.Until(d => d.FindElement(By.TagName("h1")));

        Assert.Equal(HomeUrl, driver.Url);
        Assert.Equal("Гортензії для вашого саду - Hydrangeas", driver.Title);
        Assert.True(heading.Displayed);
    }

    // Перевірка відображення основної інформації на головній сторінці
    [Fact]
    public void HomePage_DisplaysMainInformation()
    {
        driver.Navigate().GoToUrl(HomeUrl);

        var heading = wait.Until(d => d.FindElement(By.TagName("h1")));
        var description = driver.FindElement(By.XPath("//h1/following-sibling::p"));

        Assert.Equal("Краса, яка розквітає у вашому саду", heading.Text.Trim());
        Assert.Contains("Відкрийте для себе світ гортензій", description.Text);
        Assert.Contains("Категорії гортензій", driver.PageSource);
        Assert.Contains("Популярні сорти", driver.PageSource);
    }

   // Перевірка переходів з головної сторінки до основних розділів сайту
    [Fact]
    public void HomePage_NavigateBetweenMainSections()
    {
        driver.Navigate().GoToUrl(HomeUrl);

        // Перехід до каталогу обраної категорії
        var categoryLink = wait.Until(d => d.FindElement(By.CssSelector("a.card[href*='categoryId=']")));

        new Actions(driver).MoveToElement(categoryLink).Click().Perform();

        wait.Until(d => d.Url.Contains("categoryId="));

        Assert.Contains("/Plants", driver.Url);
        Assert.Contains("categoryId=", driver.Url);

        // Повернення на головну сторінку через логотип
        var logo = wait.Until(d => d.FindElement(By.CssSelector(".navbar-brand")));

        logo.Click();

        wait.Until(d => d.Url == HomeUrl);

        Assert.Equal(HomeUrl, driver.Url);

        // Перехід до популярного сорту гортензії
        var detailsLink = wait.Until(d => d.FindElement(By.CssSelector("a.btn.btn-success.w-100[href*='/Plants/Details/']")));

        string plantUrl = detailsLink.GetAttribute("href");

        new Actions(driver).MoveToElement(detailsLink).Click().Perform();

        wait.Until(d => d.Url.Contains("/Plants/Details/"));

        Assert.Equal(plantUrl, driver.Url);

        var plantHeading = wait.Until(d => d.FindElement(By.TagName("h1")));

        Assert.True(plantHeading.Displayed);
        Assert.NotEmpty(plantHeading.Text);

        // Повернення на головну сторінку
        driver.Navigate().GoToUrl(HomeUrl);

        // Перехід до сторінки догляду
        var careButton = wait.Until(d => d.FindElement(By.LinkText("Перейти до догляду за гортензіями")));

        new Actions(driver).MoveToElement(careButton).Click().Perform();

        wait.Until(d => d.Url.Contains("/Care"));

        Assert.Contains("/Care", driver.Url);

        var careHeading = wait.Until(d => d.FindElement(By.TagName("h1")));

        Assert.Equal("Догляд за гортензіями", careHeading.Text.Trim());
}

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

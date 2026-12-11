using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Hydrangeas.UITests;

public class ReviewTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string PlantUrl = BaseUrl + "/Plants/Details/1";
    private const string RegisterUrl = BaseUrl + "/Account/Register";

    public ReviewTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відображення відгуків на сторінці рослини
    [Fact]
    public void Reviews_DisplaysReviewSection()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        var reviewCards = driver.FindElements( By.CssSelector(".card.border-0.shadow-sm.mb-3"));

        var emptyMessage = driver.FindElements(By.TagName("h5"));

        Assert.True(reviewCards.Count > 0 || emptyMessage.Count > 0);
    }

    // Перевірка відображення посилання на авторизацію або регістрацію для користувача
    [Fact]
    public void Reviews_UnauthorizedUser_DisplaysLoginLink()
    {
        driver.Navigate().GoToUrl(PlantUrl);

        var loginLink = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/section/div[1]/a[1]")));
        var registerLink=wait.Until(d=>d.FindElement(By.XPath("/html/body/div/main/div/section/div[1]/a[2]")));

        Assert.True(loginLink.Displayed);
        Assert.True(registerLink.Displayed);
    }

    // Перевірка успішного додавання відгуку без фотографії
    [Fact]
    public void Reviews_AuthenticatedUser_CanAddReview()
    {
        RegisterAndLogin();

        driver.Navigate().GoToUrl(PlantUrl);

        string comment = "Дуже гарний саджанець, швидка доставка!";

        var rating = new SelectElement(driver.FindElement(By.Name("Rating")));

        rating.SelectByValue("5");

        driver.FindElement(By.Name("Comment")).SendKeys(comment);

        var submitButton = driver.FindElement(By.XPath("/html/body/div/main/div/section/div[1]/div/form/button"));

        new Actions(driver).MoveToElement(submitButton).Click().Perform();

        wait.Until(d => d.PageSource.Contains(comment));

        Assert.Contains(comment, driver.PageSource);
    }

    // Перевірка додавання відгуку разом із фотографією
    [Fact]
    public void Reviews_AuthenticatedUser_CanAddReviewWithPhoto()
    {
        RegisterAndLogin();

        driver.Navigate().GoToUrl(PlantUrl);

        string comment = "Фото до мого відгуку ";

        var rating = new SelectElement(driver.FindElement(By.Name("Rating")));

        rating.SelectByValue("5");

        driver.FindElement(By.Name("Comment")).SendKeys(comment);

        string photoPath = @"C:\Users\zkozy\OneDrive\Рабочий стол\Hydrangeas\Hydrangeas\wwwroot\images\plants\limelight.jpg";
        driver.FindElement(By.Name("Photo")).SendKeys(photoPath);

        var submitButton = driver.FindElement(By.XPath("/html/body/div/main/div/section/div[1]/div/form/button"));

        new Actions(driver).MoveToElement(submitButton).Click().Perform();

        wait.Until(d => d.PageSource.Contains(comment));

        var reviewPhoto = driver.FindElement(By.CssSelector("img[alt='Фотографія до відгуку']"));

        Assert.True(reviewPhoto.Displayed);
        Assert.Contains(comment, driver.PageSource);
    }

    // Перевірка неможливості надіслати порожній відгук
    [Fact]
    public void Reviews_EmptyComment_CannotBeSubmitted()
    {
        RegisterAndLogin();

        driver.Navigate().GoToUrl(PlantUrl);

        var rating = new SelectElement(driver.FindElement(By.Name("Rating")));

        rating.SelectByValue("5");

        var commentField = driver.FindElement(By.Name("Comment"));

        var submitButton = driver.FindElement(By.XPath("/html/body/div/main/div/section/div[1]/div/form/button"));

        new Actions(driver).MoveToElement(submitButton).Click().Perform();

        Assert.Equal("", commentField.GetAttribute("value"));
        Assert.Equal(PlantUrl, driver.Url);
    }

    // Реєстрація та авторизація тестового користувача
    private void RegisterAndLogin()
    {
        driver.Navigate().GoToUrl(RegisterUrl);

        var email = $"test{Guid.NewGuid():N}@gmail.com";
        var password = "Test123!";

        driver.FindElement(By.Name("FullName")).SendKeys("Тестовий Користувач");
        driver.FindElement(By.Name("Email")).SendKeys(email);
        driver.FindElement(By.Name("Password")).SendKeys(password);
        driver.FindElement(By.Name("ConfirmPassword")).SendKeys(password);

        var registerButton = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));
        new Actions(driver).MoveToElement(registerButton).Click().Perform();

        wait.Until(d => d.Url.Contains("/Account/Login"));

        driver.FindElement(By.Name("Email")).SendKeys(email);
        driver.FindElement(By.Name("Password")).SendKeys(password);

        var loginButton = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));
        new Actions(driver).MoveToElement(loginButton).Click().Perform();

        wait.Until(d => d.Url == BaseUrl + "/");
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

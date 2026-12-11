using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using HydrangeaGarden.Data;
using Microsoft.EntityFrameworkCore;

namespace Hydrangeas.UITests;

public class AccountTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string RegisterUrl = BaseUrl + "/Account/Register";
    private const string LoginUrl = BaseUrl + "/Account/Login";

    public AccountTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відкриття сторінки реєстрації
    [Fact]
    public void Account_RegisterPageLoads()
    {
        driver.Navigate().GoToUrl(RegisterUrl);

        var form=wait.Until(d=>d.FindElement(By.TagName("h2")));

        Assert.Contains("Реєстрація", driver.PageSource);
        Assert.Equal("Створення облікового запису", form.Text);
    }

    // Перевірка реєстрації з порожніми полями
    [Fact]
    public void Account_RegisterEmptyFields()
    {
        driver.Navigate().GoToUrl(RegisterUrl);

        var button = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));
        new Actions(driver).MoveToElement(button).Click().Perform();

        var nameError=wait.Until(d=>d.FindElement(By.Id("FullName-error")));
        var emailError=wait.Until(d=>d.FindElement(By.Id("Email-error")));
        var passwordError=wait.Until(d=>d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/div[3]/span")));
        var confirmation=wait.Until(d=>d.FindElement(By.Id("ConfirmPassword-error")));

       Assert.True(nameError.Displayed);
       Assert.Equal("Введіть ім'я та прізвище", nameError.Text);
       Assert.True(emailError.Displayed);
       Assert.Equal("Введіть електронну пошту", emailError.Text);
       Assert.True(passwordError.Displayed);
       Assert.Equal("Введіть пароль", passwordError.Text);
       Assert.True(confirmation.Displayed);
       Assert.Equal("Підтвердіть пароль", confirmation.Text);
    }

    // Перевірка реєстрації з різними паролями
    [Fact]
    public void Account_RegisterPasswordMismatch()
    {
        driver.Navigate().GoToUrl(RegisterUrl);

        driver.FindElement(By.Name("FullName")).SendKeys("Тестовий Користувач");
        driver.FindElement(By.Name("Email")).SendKeys($"test@gmail.com");
        driver.FindElement(By.Name("Password")).SendKeys("Test123!");
        driver.FindElement(By.Name("ConfirmPassword")).SendKeys("Different123!");
        
        var button = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));
        new Actions(driver).MoveToElement(button).Click().Perform();

        var passwordError=wait.Until(d=>d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/div[4]/span")));
        Assert.True(passwordError.Displayed);
        Assert.Equal("Паролі не збігаються", passwordError.Text);
    }

    // Перевірка успішної реєстрації нового користувача
    [Fact]
    public void Account_RegisterSuccessfully()
    {
        driver.Navigate().GoToUrl(RegisterUrl);

        var email = $"test{Guid.NewGuid():N}@gmail.com";

        driver.FindElement(By.Name("FullName")).SendKeys("Тестовий Користувач");
        driver.FindElement(By.Name("Email")).SendKeys(email);
        driver.FindElement(By.Name("Password")).SendKeys("Test123!");
        driver.FindElement(By.Name("ConfirmPassword")).SendKeys("Test123!");

        var button = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));
        new Actions(driver).MoveToElement(button).Click().Perform();

        wait.Until(d => d.Url.Contains("/Account/Login"));

        Assert.Contains("/Account/Login", driver.Url);
    }

    // Перевірка входу з неправильними обліковими даними
    [Fact]
    public void Account_LoginInvalidCredentials()
    {
        driver.Navigate().GoToUrl(LoginUrl);

        driver.FindElement(By.Name("Email")).SendKeys("wrong@gmail.com");
        driver.FindElement(By.Name("Password")).SendKeys("Wrong123!");

        var button = driver.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button"));
        new Actions(driver).MoveToElement(button).Click().Perform();

        wait.Until(d => d.PageSource.Contains("Неправильна електронна пошта або пароль."));

        Assert.Contains("Неправильна електронна пошта або пароль.", driver.PageSource);
    }

    // Перевірка успішної авторизації користувача
    [Fact]
    public void Account_LoginSuccessfully()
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

        var loginButton = driver.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button"));
        new Actions(driver).MoveToElement(loginButton).Click().Perform();

        wait.Until(d => d.Url == BaseUrl + "/");
        var greeting=wait.Until(d=>d.FindElement(By.CssSelector("body > header > nav > div > div > ul.navbar-nav.ms-auto.align-items-sm-center > li:nth-child(3) > span")));

        Assert.Equal("Вітаємо, Тестовий Користувач!", greeting.Text);

    }

    // Перевірка виходу з облікового запису
    [Fact]
    public void Account_LogoutSuccessfully()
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

        var loginButton = driver.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button"));
        new Actions(driver).MoveToElement(loginButton).Click().Perform();

        var logoutButton=wait.Until(d=>d.FindElement(By.XPath("/html/body/header/nav/div/div/ul[2]/li[4]/form/button")));
        new Actions(driver).MoveToElement(logoutButton).Click().Perform();

        var page=wait.Until(d => d.Url == BaseUrl + "/");
        var loginLink=wait.Until(d=>d.FindElement(By.CssSelector("body > header > nav > div > div > ul.navbar-nav.ms-auto.align-items-sm-center > li:nth-child(2) > a")));
        var registerLink=wait.Until(d=>d.FindElement(By.CssSelector("body > header > nav > div > div > ul.navbar-nav.ms-auto.align-items-sm-center > li:nth-child(3) > a")));
    
        Assert.DoesNotContain("Вітаємо, Тестовий Користувач!", driver.PageSource);
        Assert.True(loginLink.Displayed);
        Assert.True(registerLink.Displayed);
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

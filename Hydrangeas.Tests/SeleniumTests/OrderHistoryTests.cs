using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class OrderHistoryTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string RegisterUrl = BaseUrl + "/Account/Register";
    private const string OrdersUrl = BaseUrl + "/Orders";

    public OrderHistoryTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відображення порожньої історії замовлень
    [Fact]
    public void Orders_EmptyHistory_DisplaysMessage()
    {
        RegisterAndLogin();

        driver.Navigate().GoToUrl(OrdersUrl);

        var heading = wait.Until(d => d.FindElement(By.TagName("h1")));
        var message = wait.Until(d => d.FindElement(By.TagName("h4")));

        Assert.Equal("Мої замовлення", heading.Text);
        Assert.Equal("У вас ще немає замовлень", message.Text);
        Assert.True(message.Displayed);
        Assert.Empty(driver.FindElements(By.CssSelector("div.card.shadow-sm.border-0.mb-4")));

        var catalogButton = driver.FindElement(By.LinkText("Перейти до каталогу"));

        Assert.True(catalogButton.Displayed);
    }

    // Перевірка відображення оформленого замовлення в історії
    [Fact]
    public void Orders_DisplaysSuccessfullyCreatedOrder()
    {
        RegisterAndLogin();
        AddPlantToCart();

        driver.Navigate().GoToUrl(BaseUrl + "/Checkout");

        driver.FindElement(By.Id("CustomerName")).SendKeys("Тестовий Користувач");
        driver.FindElement(By.Id("Phone")).SendKeys("+380991234567");
        driver.FindElement(By.Id("Email")).SendKeys("test@gmail.com");
        driver.FindElement(By.Id("DeliveryAddress")).SendKeys("м. Київ, вул. Хрещатик, 1");

        new Actions(driver).MoveToElement(driver.FindElement(By.Id("contactEmail"))).Click().Perform();

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div[1]/div/div/form/button")));
        new Actions(driver).MoveToElement(button).Click().Perform();

        wait.Until(d => d.Url.Contains("/Checkout/Success"));

        driver.Navigate().GoToUrl(OrdersUrl);

        var order = wait.Until(d => d.FindElement(By.CssSelector("div.card.shadow-sm.border-0.mb-4")));

        Assert.True(order.Displayed);
        Assert.Contains("Замовлення №", order.Text);
        Assert.Contains("Товари:", order.Text);
        Assert.Contains("Limelight", order.Text);
        Assert.Contains("× 1", order.Text);
        Assert.Contains("350,00 грн", order.Text);
        Assert.Contains("Загальна сума:", order.Text);
        Assert.Contains("Переглянути замовлення", order.Text);
    }

    // Перевірка переходу до деталей замовлення з історії
    [Fact]
    public void Orders_OpenOrderDetails()
    {
        RegisterAndLogin();
        AddPlantToCart();

        driver.Navigate().GoToUrl(BaseUrl + "/Checkout");

        driver.FindElement(By.Id("CustomerName")).SendKeys("Тестовий Користувач");
        driver.FindElement(By.Id("Phone")).SendKeys("+380991234567");
        driver.FindElement(By.Id("Email")).SendKeys("test@gmail.com");
        driver.FindElement(By.Id("DeliveryAddress")).SendKeys("м. Київ, вул. Хрещатик, 1");

        new Actions(driver).MoveToElement(driver.FindElement(By.Id("contactEmail"))).Click().Perform();

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div[1]/div/div/form/button")));
        new Actions(driver).MoveToElement(button).Click().Perform();

        wait.Until(d => d.Url.Contains("/Checkout/Success"));

        driver.Navigate().GoToUrl(OrdersUrl);

        var detailsButton = wait.Until(d => d.FindElement(By.LinkText("Переглянути замовлення")));

        new Actions(driver).MoveToElement(detailsButton).Click().Perform();

        wait.Until(d => d.Url.Contains("/Checkout/Success"));

        var pageText = driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("Замовлення успішно оформлено!", pageText);
        Assert.Contains("Тестовий Користувач", pageText);
        Assert.Contains("+380991234567", pageText);
        Assert.Contains("test@gmail.com", pageText);
        Assert.Contains("м. Київ, вул. Хрещатик, 1", pageText);
        Assert.Contains("Limelight", pageText);

        var total= driver.FindElement(By.CssSelector("body > div > main > div > div:nth-child(3) > div > div > table > tfoot > tr > th:nth-child(2)"));
        Assert.Equal("350,00 грн", total.Text);
    }

    // Перевірка заборони доступу до історії замовлень без авторизації
    [Fact]
    public void Orders_UnauthorizedUser()
    {
        driver.Navigate().GoToUrl(BaseUrl);

        var pageText = driver.FindElement(By.TagName("body")).Text;

        Assert.DoesNotContain("Мої замовлення", pageText);
    }

    // Додавання саджанця до кошика
    private void AddPlantToCart()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var button = wait.Until(d => d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(button).Click().Perform();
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

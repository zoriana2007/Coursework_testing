using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace Hydrangeas.UITests;

public class CheckoutTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string CheckoutUrl = BaseUrl + "/Checkout";
    private const string RegisterUrl = BaseUrl + "/Account/Register";

    public CheckoutTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка доступу до оформлення замовлення без авторизації
    [Fact]
    public void Checkout_RequiresAuthorization()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var addButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

        new Actions(driver).MoveToElement(addButton).Click().Perform();

        driver.Navigate().GoToUrl(CheckoutUrl);

        wait.Until(d => d.Url.Contains("/Account/Login"));

        Assert.Contains("/Account/Login", driver.Url);
    }

    // Перевірка успішного відкриття сторінки оформлення замовлення
    [Fact]
    public void Checkout_LoadsSuccessfully()
    {
        AddPlantToCart();
        RegisterAndLogin();

        driver.Navigate().GoToUrl(CheckoutUrl);

        var heading = wait.Until(d =>d.FindElement(By.TagName("h1")));

        var name = wait.Until(d =>d.FindElement(By.Name("CustomerName")));

        var phone = wait.Until(d =>d.FindElement(By.Name("Phone")));

        var email = wait.Until(d =>d.FindElement(By.Name("Email")));

        var address = wait.Until(d =>d.FindElement(By.Name("DeliveryAddress")));

        var submitButton = wait.Until(d =>d.FindElement(By.XPath("//button[@type='submit']")));

        Assert.Equal("Оформлення замовлення", heading.Text);
        Assert.True(name.Displayed);
        Assert.True(phone.Displayed);
        Assert.True(email.Displayed);
        Assert.True(address.Displayed);
        Assert.True(submitButton.Displayed);
    }

    // Перевірка успішного оформлення замовлення
    [Fact]
    public void Checkout_SuccessfullyCreatesOrder()
    {
        RegisterAndLogin();
        AddPlantToCart();

        driver.Navigate().GoToUrl(CheckoutUrl);

        driver.FindElement(By.Id("CustomerName")).SendKeys("Тестовий користувач");
        driver.FindElement(By.Id("Phone")).SendKeys("+380991234567");
        driver.FindElement(By.Id("Email")).SendKeys("test@gmail.com");
        driver.FindElement(By.Id("DeliveryAddress")).SendKeys("м. Київ, вул. Хрещатик, 1");

        new Actions(driver).MoveToElement(driver.FindElement(By.Id("contactEmail"))).Click().Perform();

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div/div[1]/div/div/form/button"))).Click().Perform();

        wait.Until(d => d.Url.Contains("/Checkout/Success"));

        var pageText = driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("Замовлення успішно оформлено!", pageText);
        Assert.Contains("Тестовий користувач", pageText);
        Assert.Contains("+380991234567", pageText);
        Assert.Contains("test@gmail.com", pageText);
        Assert.Contains("м. Київ, вул. Хрещатик, 1", pageText);

        var orderTable = driver.FindElement(By.TagName("table"));

        Assert.Contains("Limelight", orderTable.Text);
        Assert.Contains("350", orderTable.Text);
    }

    // Перевірка очищення кошика після оформлення замовлення
    [Fact]
    public void Checkout_ClearsCartAfterSuccessfulOrder()
    {
        RegisterAndLogin();
        AddPlantToCart();

        driver.Navigate().GoToUrl(CheckoutUrl);

        driver.FindElement(By.Id("CustomerName")).SendKeys("Тестовий користувач");
        driver.FindElement(By.Id("Phone")).SendKeys("+380991234567");
        driver.FindElement(By.Id("Email")).SendKeys("test@gmail.com");
        driver.FindElement(By.Id("DeliveryAddress")).SendKeys("м. Київ, вул. Хрещатик, 1");

        new Actions(driver).MoveToElement(driver.FindElement(By.Id("contactEmail"))).Click().Perform();

        new Actions(driver).MoveToElement(driver.FindElement(By.XPath("/html/body/div/main/div/div/div[1]/div/div/form/button"))).Click().Perform();

        wait.Until(d => d.Url.Contains("/Checkout/Success"));

        driver.Navigate().GoToUrl(BaseUrl + "/Cart");

        wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains("Кошик"));

        var pageText = driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("Кошик", pageText);
        Assert.DoesNotContain("Limelight", pageText);
        Assert.Contains("Ваш кошик поки порожній", pageText);
    }

    // Перевірка оформлення замовлення з порожніми полями
    [Fact]
    public void Checkout_EmptyFields_ShowsValidation()
    {
        AddPlantToCart();
        RegisterAndLogin();

        driver.Navigate().GoToUrl(CheckoutUrl);

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div[1]/div/div/form/button")));

        new Actions(driver).MoveToElement(button).Click().Perform();

        var nameError = wait.Until(d =>d.FindElement(By.Id("CustomerName-error")));

        var phoneError = wait.Until(d =>d.FindElement(By.Id("Phone-error")));

        var emailError = wait.Until(d =>d.FindElement(By.Id("Email-error")));

        var addressError = wait.Until(d =>d.FindElement(By.Id("DeliveryAddress-error")));

        Assert.True(nameError.Displayed);
        Assert.Equal("Введіть ім'я та прізвище", nameError.Text);

        Assert.True(phoneError.Displayed);
        Assert.Equal("Введіть номер телефону", phoneError.Text);

        Assert.True(emailError.Displayed);
        Assert.Equal("Введіть електронну пошту", emailError.Text);

        Assert.True(addressError.Displayed);
        Assert.Equal("Введіть адресу доставки", addressError.Text);
    }

    // Перевірка вибору різних способів зв'язку з покупцем
    [Fact]
    public void Checkout_SelectContactPreference()
    {
        AddPlantToCart();
        RegisterAndLogin();

        driver.Navigate().GoToUrl(CheckoutUrl);

        var emailOption = wait.Until(d =>d.FindElement(By.Id("contactEmail")));

        var phoneOption = wait.Until(d =>d.FindElement(By.Id("contactPhone")));

        var noneOption = wait.Until(d =>d.FindElement(By.Id("contactNone")));

        new Actions(driver).MoveToElement(phoneOption).Click().Perform();

        Assert.True(phoneOption.Selected);

        new Actions(driver).MoveToElement(noneOption).Click().Perform();

        Assert.True(noneOption.Selected);

        new Actions(driver).MoveToElement(emailOption).Click().Perform();

        Assert.True(emailOption.Selected);
    }

    // Перевірка повернення зі сторінки оформлення до кошика
    [Fact]
    public void Checkout_ReturnToCart()
    {
        AddPlantToCart();
        RegisterAndLogin();

        driver.Navigate().GoToUrl(CheckoutUrl);

        var cartButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div[2]/div/div/a")));

        new Actions(driver).MoveToElement(cartButton).Click().Perform();

        wait.Until(d => d.Url.Contains("/Cart"));

        Assert.Contains("/Cart", driver.Url);
        Assert.Contains("Limelight", driver.PageSource);
    }

    // Додавання саджанця до кошика
    private void AddPlantToCart()
    {
        driver.Navigate().GoToUrl(BaseUrl + "/Plants/Details/1");

        var button = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div[2]/div[2]/form/button")));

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

        var registerButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));

        new Actions(driver).MoveToElement(registerButton).Click().Perform();

        wait.Until(d => d.Url.Contains("/Account/Login"));

        driver.FindElement(By.Name("Email")).SendKeys(email);
        driver.FindElement(By.Name("Password")).SendKeys(password);

        var loginButton = wait.Until(d =>d.FindElement(By.XPath("/html/body/div/main/div/div/div/div/div/form/button")));

        new Actions(driver).MoveToElement(loginButton).Click().Perform();

        wait.Until(d => d.Url == BaseUrl + "/");
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

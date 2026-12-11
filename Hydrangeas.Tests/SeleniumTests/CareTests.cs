using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Hydrangeas.UITests;

public class CareTests : IDisposable
{
    private readonly ChromeDriver driver;
    private readonly WebDriverWait wait;

    private const string BaseUrl = "http://localhost:5033";
    private const string CareUrl = BaseUrl + "/Care";

    public CareTests()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Перевірка відображення всіх розділів догляду за гортензіями
    [Fact]
    public void Care_DisplaysAllCareSections()
    {
        driver.Navigate().GoToUrl(CareUrl);

        var sections = wait.Until(d =>d.FindElements(By.CssSelector(".row.g-4 .card")));

        Assert.Equal(6, sections.Count);

        var pageText = driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("Вибір місця", pageText);
        Assert.Contains("Полив", pageText);
        Assert.Contains("Підживлення", pageText);
        Assert.Contains("Обрізування", pageText);
        Assert.Contains("Підготовка до зими", pageText);
        Assert.Contains("Мульчування", pageText);
    }

    // Перевірка завантаження PDF-файлу
    [Fact]
    public void Care_DownloadPdfFile()
    {
        string downloadFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads");

        driver.Navigate().GoToUrl(CareUrl);

        var file = driver.FindElement(By.LinkText("Завантажити пам'ятку (PDF)"));

        string fileName = file.GetAttribute("download");
        string downloadPath = Path.Combine(downloadFolder, fileName);

        if (File.Exists(downloadPath))
        {
            File.Delete(downloadPath);
        }

        new Actions(driver).MoveToElement(file).Click().Perform();

        bool downloaded = wait.Until(d => File.Exists(downloadPath));

        Assert.True(downloaded);
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}

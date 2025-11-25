using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Threading;

namespace Lab5_V1;

public class Tests
{
    private IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();

        driver.Manage().Window.Maximize();
    }

    [Test]
    public void Test1()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/add_remove_elements/");

        driver.FindElement(By.XPath("//button[text()='Add Element']")).Click();

        var deleteBtn = driver.FindElement(By.ClassName("added-manually"));
        Assert.That(deleteBtn.Displayed, Is.True);

        deleteBtn.Click();

        var deletedButtons = driver.FindElements(By.ClassName("added-manually"));
        Assert.That(deletedButtons.Count, Is.EqualTo(0));
    }

    [Test]
    public void Test2()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");
        var checkboxes = driver.FindElements(By.CssSelector("input[type='checkbox']"));

        Assert.That(checkboxes[0].Selected, Is.False);
        Assert.That(checkboxes[1].Selected, Is.True);

        checkboxes[0].Click();

        Assert.That(checkboxes[0].Selected, Is.True);
    }

    [Test]
    public void Test3()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");

        var dropdownElement = driver.FindElement(By.Id("dropdown"));

        var selectObject = new SelectElement(dropdownElement);

        selectObject.SelectByText("Option 1");

        Assert.That(selectObject.SelectedOption.Text, Is.EqualTo("Option 1"), "Помилка: Option 1 не вибралась!");

        selectObject.SelectByText("Option 2");
        Assert.That(selectObject.SelectedOption.Text, Is.EqualTo("Option 2"), "Помилка: Option 2 не вибралась!");
    }

    [Test]
    public void Test4()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/inputs");
        var inputField = driver.FindElement(By.TagName("input"));

        inputField.SendKeys("12345");

        Assert.That(inputField.GetAttribute("value"), Is.EqualTo("12345"));
    }

    [Test]
    public void Test5()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/status_codes");

        var link200 = driver.FindElement(By.LinkText("200"));

        link200.Click();

        Assert.That(driver.Url, Does.Contain("status_codes/200"), "Помилка: URL не змінився на очікуваний!");

        var contentText = driver.FindElement(By.TagName("p")).Text;
        Assert.That(contentText, Does.Contain("200 status code"));

        driver.Navigate().Back();
    }

    [Test]
    public void Test6()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_controls");

        driver.FindElement(By.CssSelector("#checkbox-example button")).Click();

        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.FindElement(By.Id("message")).Displayed);

        Assert.That(driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's gone!"));

        Assert.That(driver.FindElements(By.Id("checkbox")).Count, Is.EqualTo(0));


        var inputField = driver.FindElement(By.CssSelector("#input-example input"));

        Assert.That(inputField.Enabled, Is.False, "Поле має бути вимкнене спочатку!");

        driver.FindElement(By.CssSelector("#input-example button")).Click();

        wait.Until(d => d.FindElement(By.Id("message")).Text == "It's enabled!");

        Assert.That(driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's enabled!"));

        Assert.That(inputField.Enabled, Is.True, "Поле не активувалося!");

        inputField.SendKeys("Selenium");
        Assert.That(inputField.GetAttribute("value"), Is.EqualTo("Selenium"));
    }

    [Test]
    public void Test7()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/upload");

        string tempFilePath = System.IO.Path.GetTempFileName();
        System.IO.File.WriteAllText(tempFilePath, "Content of the test file");

        driver.FindElement(By.Id("file-upload")).SendKeys(tempFilePath);

        driver.FindElement(By.Id("file-submit")).Click();

        var header = driver.FindElement(By.TagName("h3"));
        Assert.That(header.Text, Is.EqualTo("File Uploaded!"), "Файл не завантажився успішно!");

        System.IO.File.Delete(tempFilePath);
    }

    [Test]
    public void Test8()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");

        driver.FindElement(By.XPath("//button[text()='Click for JS Alert']")).Click();

        IAlert alert1 = driver.SwitchTo().Alert();

        Assert.That(alert1.Text, Is.EqualTo("I am a JS Alert"));

        alert1.Accept();

        Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You successfully clicked an alert"));


        driver.FindElement(By.XPath("//button[text()='Click for JS Confirm']")).Click();
        IAlert alert2 = driver.SwitchTo().Alert();
        Assert.That(alert2.Text, Is.EqualTo("I am a JS Confirm"));

        alert2.Dismiss();

        Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You clicked: Cancel"));


        driver.FindElement(By.XPath("//button[text()='Click for JS Prompt']")).Click();
        IAlert alert3 = driver.SwitchTo().Alert();

        string myText = "Lab 5";
        alert3.SendKeys(myText);

        alert3.Accept();

        Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo($"You entered: {myText}"));
    }

    [Test]
    public void Test9()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/windows");

        string originalWindow = driver.CurrentWindowHandle;

        driver.FindElement(By.LinkText("Click Here")).Click();

        Thread.Sleep(1000);

        foreach (string windowHandle in driver.WindowHandles)
        {
            if (originalWindow != windowHandle)
            {
                driver.SwitchTo().Window(windowHandle);
                break;
            }
        }

        Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));

        driver.Close();
        driver.SwitchTo().Window(originalWindow);
    }

    [Test]
    public void Test10()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/notification_message_rendered");

        driver.FindElement(By.LinkText("Click here")).Click();

        var flashMessage = driver.FindElement(By.Id("flash"));

        Assert.That(flashMessage.Text, Does.Contain("Action"), "Повідомлення не містить очікуваний текст!");
    }

    [TearDown]
    public void TearDown()
    {
        if (driver != null)
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberMart
{
    [TestClass]
    public class TestClass
    {
        public TestContext instance;
        public TestContext TestContext
        {
            set { instance = value; }
            get { return instance; }
        }



        [TestMethod]

        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML", "data.xml", "Login", DataAccessMethod.Sequential)]
        public void login_ValidCreden()
        {
            IWebDriver driver = new ChromeDriver();
            string url = TestContext.DataRow["url"].ToString();

            string emaill = TestContext.DataRow["email"].ToString();

            string passwd = TestContext.DataRow["password"].ToString();

            //string locator = TestContext.DataRow["locator"].ToString();

            //string welcomeMessage = TestContext.DataRow["message"].ToString();

            // driver.Url = url;
            driver.Navigate().GoToUrl("https://cybermart.pk/");
            // driver.Url = "https://cybermart.pk/";
            driver.Manage().Window.Maximize();
            SigninPage obj = new SigninPage(driver);
            obj.Main(emaill, passwd);

            //obj.Main("ahmadraza11m18@gmail.com", "Cybermart123@");

        }

        [TestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV", "data#.csv", "data.csv", DataAccessMethod.Sequential)]
        public void login_ValidCredent()
        {
            IWebDriver driver = new ChromeDriver();
            string url = TestContext.DataRow["url"].ToString();

            string emaill = TestContext.DataRow["email"].ToString();

            string passwdd = TestContext.DataRow["passwd"].ToString();


            driver.Navigate().GoToUrl("https://cybermart.pk/");

            driver.Manage().Window.Maximize();
            SigninPage obj = new SigninPage(driver);
            obj.Main(emaill, passwdd);

        }


        [TestMethod]
        public void SignupForm()
        {
            IWebDriver driver = new ChromeDriver();
            Program.log.Info("open the url ");
            driver.Navigate().GoToUrl("https://cybermart.pk/");
            Program.log.Info("the open url is https://cybermart.pk/");
            driver.Manage().Window.Maximize();


            SignupPage obj1 = new SignupPage(driver);


            obj1.SignupMethod("Ahmad", "Raza", "ahmadraza11m18@gmail.com", "Cybermart123@", "Cybermart123@");
        }

        [TestMethod]
        public void Contact()
        {
            string url = "https://cybermart.pk/";
            GeneralClass obj = new GeneralClass("Chrome", url);
            Contact_Us obj2 = new Contact_Us();
            obj2.Contct("Ahmad Raza", "ahmadjee3354@gmail.com", "03006457890", "Hi CybertMart Team ");


        }
        [TestMethod]

        public void Searchh()
        {
            string url = "https://cybermart.pk/";
            GeneralClass obj = new GeneralClass("Chrome", url);

            HomePage obj3 = new HomePage();
            obj3.Search("perfume");


        }
        [TestMethod]
        public void Cart()
        {


        }

    }

}

//Chnages in Contact US and Data Source Files 
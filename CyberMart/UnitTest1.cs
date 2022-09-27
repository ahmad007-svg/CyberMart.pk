

using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System;
using System.Threading;
using System.Windows.Forms;
using Keys = OpenQA.Selenium.Keys;

namespace CyberMart
{
    [TestClass]
    public class BaseClass
    {
        [TestMethod]
        public void SignupForm()
        {
            IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://cybermart.pk/");

            driver.Manage().Window.Maximize();
            SigninPage obj = new SigninPage(driver);

            SignupPage obj1 = new SignupPage(driver);

            obj1.Signup("Ahmad", "Raza", "sgsgs", "ahmadraza11m18@gmail.com", "Cybermart123@", "Cybermart123@", "sasd");



        }
        [TestMethod]
        public void LoginPage()
        {



            

            IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://cybermart.pk/");

            driver.Manage().Window.Maximize();
            SigninPage obj = new SigninPage(driver);

            obj.signin("ahmadraza11m18@gmail.com", "Cybermart123@");

      

          
      
        
        


        }



       
    }




}
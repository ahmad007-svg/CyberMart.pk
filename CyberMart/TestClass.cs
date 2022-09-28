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

           [TestMethod]

           public void login_ValidCreden()
           {
               IWebDriver driver = new ChromeDriver();

               driver.Url = "https://cybermart.pk/";
               driver.Manage().Window.Maximize();
               SigninPage obj = new SigninPage(driver);
               obj.Main("ahmadraza11m18@gmail.com", "Cybermart123@");

           }
        [TestMethod]
        public void SignupForm()
        {
            IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://cybermart.pk/");

            driver.Manage().Window.Maximize();


            SignupPage obj1 = new SignupPage(driver);


            obj1.SignupMethod("Ahmad","Raza", "ahmadraza11m18@gmail.com", "Cybermart123@", "Cybermart123@");
        }



    }

}

//Chnages
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System;

namespace CyberMart
{
    public class SigninPage



    {
        IWebDriver driver;

        By myAccount = By.XPath("//span[text()='Your account']");
        By emaill = By.Id("email");
        By pass = By.Id("pass");
        By btn = By.Id("send2");
        
     public SigninPage(IWebDriver d)
        {
            driver = d;
        }
        public void signin(string email, string password)
        {
            driver.FindElement(myAccount).Click();
            driver.FindElement(emaill);
            driver.FindElement(pass);
            driver.FindElement(btn).Click();
        }

    }

}



    
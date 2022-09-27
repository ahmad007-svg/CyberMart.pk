using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System;

namespace CyberMart {

    public class SignupPage


    {
        IWebDriver driver;

        By start = By.XPath("(//a[text()='Start Here.'])[1]");
        By fname = By.Id("firstname");
        By lname = By.Id("lastname");
        By chkb1 = By.XPath("//span[text()='Sign Up for Newsletter']");
        By emaill = By.Id("email_address");
        By pass = By.Id("password");
        By pass1 = By.Id("password-confirmation");
        By remchk = By.XPath("(//span[contains(text(),'Remember Me')])[1]");
        By create = By.XPath("(//span[text()='Create an Account'])[1]");

        public SignupPage(IWebDriver d)
        {
            driver = d;
        }

        public void Signup(string fnamee, string lnamee,string chkbb1,string emailll,string passs,string passs1,string remchkk )
        {
            driver.FindElement(start).Click();
            driver.FindElement(fname).SendKeys(fnamee);
            driver.FindElement(lname).SendKeys(lnamee);
            driver.FindElement(chkb1).Click();
            driver.FindElement(emaill).SendKeys(emailll);
            driver.FindElement(pass).SendKeys(passs);
            driver.FindElement(pass1).SendKeys(passs1);
            remeber();
          
            driver.FindElement(create).Click();
        }

        public void remeber()
        {
            if (!driver.FindElement(remchk).Selected)
            {
                driver.FindElement(remchk).Click();
            }
        }



























    }
}


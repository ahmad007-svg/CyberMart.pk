using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System.Threading;

namespace CyberMart
{

    public class SignupPage : GeneralClass 


    {
        By myAccountt = By.XPath("//span[text()='Your account']");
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

        public void SignupMethod(string fnamee, string lnamee, string emailll, string passs, string passs1)
        {
            IWebElement click = driver.FindElement(myAccountt);
            Program.log.Info("click the my account button");
            click.Click();
            Program.log.Info("the clike link is" + myAccountt);
            findElement(start).Click();
            findElement(fname).SendKeys(fnamee);
            findElement(lname).SendKeys(lnamee);
            findElement(chkb1).Click();
            findElement(emaill).SendKeys(emailll);
            findElement(pass).SendKeys(passs);
            findElement(pass1).SendKeys(passs1);
            CheckButton(remchk);

            findElement(create).Click();
        }





    }
}


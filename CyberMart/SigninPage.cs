using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CyberMart
{
    public class SigninPage : GeneralClass



    {
      
        By myAccount = By.XPath("//span[text()='Your account']");
        By emaill = By.Id("email");
        By pass = By.Id("pass");
        By btn = By.Id("send2");
        
     public SigninPage(IWebDriver d)
        {
            driver = d;
        }
        public void ClickLink()
        {
            IWebElement click = driver.FindElement(myAccount);
        
            click.Click();

        }
        public void email(string mail)
        {
            type(emaill, mail);

        }
        public void paswd(string pwd)
        {
            type(pass, pwd);

        }

        public void button()
        {
          driver.FindElement(btn).Click();
        }
        public void Main(string mail, string pwd)
        {


            ClickLink();
            email(mail);
            paswd(pwd);
            button();
            string text;
            try
            {
                text = driver.FindElement(By.XPath("//*[@id='utilities-main']/div[1]/div[2]/div/p[1]/a")).GetAttribute("text");
            }
            catch
            {
                try
                {
                    text = driver.FindElement(By.XPath("//*[@id='utilities-main']/div[1]/div[2]/div/p[1]/a")).GetAttribute("value");
                }
                catch
                {
                    text = driver.FindElement(By.XPath("//*[@id='utilities-main']/div[1]/div[2]/div/p[1]/a")).GetAttribute("innerHTML");
                }
            }


            string expt_ret = text;
            Assert.AreEqual(expt_ret,"Hi ahmad");

            Program.log.Info("URL opened");
           // Program.log.InfoFormat("URL opened");


        }




        //changes



    }

}



    
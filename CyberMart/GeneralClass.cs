using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace CyberMart
{
   public class GeneralClass
    {
       public static IWebDriver driver;
       public  IWebElement findElement(By locator)
        {
            return driver.FindElement(locator);
        }
       public  void type(By locator, String text)
        {
            IWebElement element = findElement(locator);
            //element.Clear();
            
            element.SendKeys(text);
    
        
        
        }


        public void CheckButton(By path)
        {
            if (!driver.FindElement(path).Selected)
            {
                driver.FindElement(path).Click();
            }
        }


        public void Clickable(By findElement)
        {
            IWebElement element = driver.FindElement(findElement);
            element.Click();
        }
    }

}

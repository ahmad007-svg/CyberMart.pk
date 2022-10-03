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
    public  class HomePage :GeneralClass
    {


        By ser = By.XPath("//input[@id='search']");
        
        By search = By.XPath("//button[@title='Search']");
        







        public void Search(string serh )

        {


            findElement(ser).SendKeys(serh);
          


            Clickable(search);     // Search

        }



    }
}

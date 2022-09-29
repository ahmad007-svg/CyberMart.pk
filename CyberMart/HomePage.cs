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
        
        By search = By.Id("search");








        public void Search()
        {
            Clickable(search);     // Search

        }



    }
}

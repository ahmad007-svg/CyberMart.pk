using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System.Threading;
using Microsoft.SqlServer.Server;
using OpenQA.Selenium.Support.Events;

namespace CyberMart

{
    public class Contact_Us : GeneralClass


    {


        By contact = By.XPath("(//span[contains(text(),'Contact Us')])[2]");

        By name = By.Id("name");

        By Emal = By.Id("email");

        By phone = By.Id("telephone");

        By cmnt = By.Id(" comment");

        By butn = By.XPath("//span[text()='Submit']");

    
        public void Contct(string nam, string mail, string nmbr, string msg)
        {
            
            
            
            Clickable(contact);

            findElement(name).SendKeys(nam);
            findElement(Emal).SendKeys(mail);
            findElement(phone).SendKeys(nmbr);
            findElement(cmnt).SendKeys(msg);
            Clickable(butn);

        }
        //changes Made

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Chrome;
using Common;
using System.IO;
using QbeiAgencies_BL;
using QbeiAgencies_Common;

namespace _034_Chrome
{
    class Program
    {
        public static DataTable dt = new DataTable();
        public static Qbeisetting_BL qubl = new Qbeisetting_BL();
        public static Qbeisetting_Entity qe = new Qbeisetting_Entity();
        public static CommonFunction fun = new CommonFunction();
        public static DataTable dt034 = new DataTable();
        public static Qbei_Entity entity = new Qbei_Entity();
        public static int i = 0;
        public static ChromeOptions option = new ChromeOptions();
        static string strParam = string.Empty;
        public static string st = string.Empty;
        static void Main(string[] args)
        {
            ///<remark>
            ///Check of args of count.
            ///</remark>
            if (args.Count() > 0)
            {
                strParam = args[0].ToString();

                testflag();
            }
            else
            {
                testflag();
            }
        }
        public static void testflag()
        {
            try
            {
                qe.starttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                qe.site = 34;
                qe.flag = 1;
                DataTable dtflag = fun.SelectFlag(34);
                int flag = Convert.ToInt32(dtflag.Rows[0]["FlagIsFinished"].ToString());

                /// <summary>
                /// Flag Number of Check.
                /// </summary>
                /// <remark>
                /// Check to flag is "0" or "1" or "2".
                /// when flag is 0,Change to flag is 1 and Continue to StartRun Process.
                /// </remark>

                if (flag == 0)
                {
                    fun.ChangeFlag(qe);
                    StartRun();
                }

                ///<remark>
                ///when flag is 1,To Continue to StartRun Process.
                ///</remark>
                else if (flag == 1)
                {
                    fun.deleteData(34);
                    fun.ChangeFlag(qe);
                    StartRun();
                }
                else
                {
                    Environment.Exit(0);
                }
            }
            catch (Exception ex)
            {
                fun.WriteLog(ex, "034-");
                Environment.Exit(0);
            }
        }

        public static void StartRun()
        {
            try
            {
                fun.setURL("034");
                fun.CreateFileAndFolder();
                fun.Qbei_Delete(34);
                fun.Qbei_ErrorDelete(34);
                if (String.IsNullOrEmpty(strParam))
                {
                    dt034 = fun.GetDatatable("034");
                }
                else
                    dt034 = fun.GetRerunData("034");
                fun.GetTotalCount("034");

                if (dt034 != null)
                {
                    ReadData();
                }
                else
                {
                    qe.site = 34;
                    qe.flag = 2;
                    qe.starttime = string.Empty;
                    qe.endtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    fun.ChangeFlag(qe);
                    Environment.Exit(0);
                }
            }
            catch (Exception ex)
            {
                fun.WriteLog(ex, "034-");
                Environment.Exit(0);
            }
        }
        public static void ReadData()
        {
            try
            {
                //var chromeOptions = new ChromeOptions();
                //chromeOptions.BinaryLocation = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
                //chromeOptions.AddExtension(@"C:\TempCRX\extension_3_3_1_0.crx");
                //chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
                //chromeOptions.AddUserProfilePreference("disable-popup-blocking", "true");
                //chromeOptions.AddArguments("-no-sandbox");
                //chromeOptions.AddArgument("--start-maximized");
                //chromeOptions.AddArgument(@"--headless");
                //chromeOptions.AddArguments(@"--log-level=3");


                var chromeOptions = new ChromeOptions();
                chromeOptions.BinaryLocation = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
                chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
                chromeOptions.AddUserProfilePreference("disable-popup-blocking", "true");
                chromeOptions.AddArguments("-no-sandbox");

                var service = ChromeDriverService.CreateDefaultService(AppDomain.CurrentDomain.BaseDirectory);
                using (IWebDriver chrome = new ChromeDriver(service, chromeOptions, TimeSpan.FromSeconds(30)))
                {
                    DataTable dt = new DataTable();
                    Qbeisetting_BL qubl = new Qbeisetting_BL();
                    Qbeisetting_Entity qe = new Qbeisetting_Entity();
                    qe.SiteID = 34;
                    dt = qubl.Qbei_Setting_Select(qe);
                    fun.url = dt.Rows[0]["Url"].ToString();
                    chrome.Url = fun.url;
                    Thread.Sleep(8000);
                    string title = chrome.Title;
                    ///<remark>
                    ///Login to mall.
                    ///</remark>
                    //2023-08-23 Start
                    try
                    {
                        Thread.Sleep(1000);
                        string username = dt.Rows[0]["UserName"].ToString();
                        Thread.Sleep(1000);
                        chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                        string password = dt.Rows[0]["Password"].ToString();
                        Thread.Sleep(1000);
                        chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                        fun.WriteLog("Navigation to Site Url success------", "034-");
                        Thread.Sleep(1000);
                        chrome.FindElement(By.ClassName("btn-primary")).Click();
                        Thread.Sleep(2000);
                        string body = chrome.FindElement(By.TagName("body")).Text;
                        if (body.Contains("メールアドレスまたはパスワードが正しくありません"))
                        {
                            fun.Qbei_ErrorInsert(34, fun.GetSiteName("034"), "Login Failed", dt034.Rows[0]["JANコード"].ToString(), dt034.Rows[0]["発注コード"].ToString(), 1, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "034");
                            fun.WriteLog("Login Failed", "034-");
                            chrome.Quit();
                            Environment.Exit(0);
                        }
                        else
                        {
                            fun.WriteLog("Login success             ------", "034-");
                            try
                            {
                                int Lastrow = dt034.Rows.Count;
                                for (i = 0; i < Lastrow; i++)
                                {
                                    if (i < Lastrow)
                                    {
                                        string od, Allbody = string.Empty;
                                        string Check_URL = chrome.Url;
                                        od = dt034.Rows[i]["発注コード"].ToString();
                                        /////////<remark> time out error 
                                        try
                                        {
                                            chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                            Thread.Sleep(4000);
                                            Check_URL = chrome.Url;
                                            if (Check_URL.Equals("https://b2b.shimano.com/bike/jp/ja/login"))
                                            {
                                                chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                                                Thread.Sleep(1000);
                                                chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                                                Thread.Sleep(1000);
                                                fun.WriteLog("Navigation to Site Url success------", "034-");
                                                chrome.FindElement(By.ClassName("btn-primary")).Click();
                                                Thread.Sleep(2000);
                                                chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                Thread.Sleep(2000);
                                            }
                                        }
                                        catch
                                        {
                                            try
                                            {
                                                chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                Thread.Sleep(4000);
                                                Check_URL = chrome.Url;
                                                if (Check_URL.Equals("https://b2b.shimano.com/bike/jp/ja/login"))
                                                {
                                                    chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                                                    Thread.Sleep(1000);
                                                    chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                                                    Thread.Sleep(1000);
                                                    fun.WriteLog("Navigation to Site Url success------", "034-");
                                                    chrome.FindElement(By.ClassName("btn-primary")).Click();
                                                    Thread.Sleep(2000);
                                                    chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                    Thread.Sleep(2000);
                                                }
                                            }
                                            catch
                                            {
                                                try
                                                {
                                                    chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                    Thread.Sleep(4000);
                                                    Check_URL = chrome.Url;
                                                    if (Check_URL.Equals("https://b2b.shimano.com/bike/jp/ja/login"))
                                                    {
                                                        chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                                                        Thread.Sleep(1000);
                                                        chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                                                        Thread.Sleep(1000);
                                                        fun.WriteLog("Navigation to Site Url success------", "034-");
                                                        chrome.FindElement(By.ClassName("btn-primary")).Click();
                                                        Thread.Sleep(2000);
                                                        chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                        Thread.Sleep(2000);
                                                    }
                                                }
                                                catch
                                                {
                                                    fun.WriteLog("Timeout Failed", "034-");
                                                    chrome.Quit();
                                                    Environment.Exit(0);
                                                }
                                            }
                                        }


                                        //////////</remark >
                                        //Thread.Sleep(2000);
                                        entity = new Qbei_Entity();
                                        entity.siteID = 34;
                                        entity.sitecode = "034";
                                        entity.janCode = dt034.Rows[i]["JANコード"].ToString();
                                        entity.partNo = dt034.Rows[i]["自社品番"].ToString();
                                        entity.makerDate = fun.getCurrentDate();
                                        entity.reflectDate = dt034.Rows[i]["最終反映日"].ToString();
                                        entity.orderCode = dt034.Rows[i]["発注コード"].ToString();

                                        entity.purchaseURL = "https://b2b.shimano.com/bike/jp/ja/product/" + entity.orderCode;


                                        if (!chrome.Url.ToString().Contains("https://b2b.shimano.com/bike/jp/ja/product/"))
                                        {
                                            Thread.Sleep(4000);
                                        }

                                        if (!string.IsNullOrWhiteSpace(entity.orderCode))
                                        {
                                            int t_counter = 0;
                                        label2:
                                            Check_URL = chrome.Url;
                                            if (Check_URL.Equals("https://b2b.shimano.com/bike/jp/ja/login"))
                                            {
                                                chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                                                Thread.Sleep(1000);
                                                chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                                                Thread.Sleep(1000);
                                                fun.WriteLog("Navigation to Site Url success------", "034-");
                                                chrome.FindElement(By.ClassName("btn-primary")).Click();
                                                Thread.Sleep(2000);
                                                chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                Thread.Sleep(3000);
                                            }
                                            if (t_counter < 3)
                                            {
                                                Thread.Sleep(2000);
                                                Allbody = chrome.FindElement(By.TagName("body")).Text;
                                                if (!string.IsNullOrWhiteSpace(Allbody))
                                                {
                                                    if (Allbody.Contains("End of sale") || Allbody.Contains("販売終了") || chrome.Url.Contains("product-not-found") || Allbody.Contains("在庫なし") || Allbody.Contains("在庫あり"))
                                                    {
                                                        string current_url = chrome.Url;
                                                        string NGbody = chrome.FindElement(By.TagName("body")).Text;
                                                        if (NGbody.Contains("End of sale") || NGbody.Contains("販売終了") || current_url.Contains("product-not-found"))
                                                        {

                                                            entity.qtyStatus = "empty";
                                                            entity.stockDate = "2100-02-01";
                                                            entity.price = dt034.Rows[i]["下代"].ToString();
                                                            entity.True_StockDate = "項目なし";
                                                            entity.True_Quantity = "項目なし";
                                                            fun.Qbei_Inserts(entity);
                                                        }
                                                        else
                                                        {
                                                            try
                                                            {
                                                                int counter = 0;
                                                            label1:
                                                                Check_URL = chrome.Url;
                                                                if (Check_URL.Equals("https://b2b.shimano.com/bike/jp/ja/login"))
                                                                {
                                                                    chrome.FindElement(By.Id("login-form-email")).SendKeys(username);
                                                                    Thread.Sleep(1000);
                                                                    chrome.FindElement(By.Id("login-form-password")).SendKeys(password);
                                                                    Thread.Sleep(1000);
                                                                    fun.WriteLog("Navigation to Site Url success------", "034-");
                                                                    chrome.FindElement(By.ClassName("btn-primary")).Click();
                                                                    Thread.Sleep(2000);
                                                                    chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                                    Thread.Sleep(3000);
                                                                }
                                                                if (counter < 3)
                                                                {
                                                                    //Thread.Sleep(2000);
                                                                    string date = string.Empty;
                                                                    string alt = string.Empty;
                                                                    string Stockbody = chrome.FindElement(By.TagName("body")).Text;

                                                                    if (Stockbody.Contains("在庫なし") || Stockbody.Contains("在庫あり"))
                                                                    {
                                                                        Thread.Sleep(1000);
                                                                        try
                                                                        {
                                                                            alt = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-stock-info/div/span")).Text;
                                                                        }
                                                                        catch
                                                                        {
                                                                            try
                                                                            {
                                                                                Thread.Sleep(2000);
                                                                                alt = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-stock-info/div/span")).Text;
                                                                            }
                                                                            catch
                                                                            {
                                                                                try
                                                                                {
                                                                                    chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                                                    Thread.Sleep(3000);
                                                                                    alt = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-stock-info/div/span")).Text;
                                                                                }
                                                                                catch
                                                                                {
                                                                                    try
                                                                                    {
                                                                                        Thread.Sleep(2000);
                                                                                        alt = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-stock-info/div/span")).Text;
                                                                                    }
                                                                                    catch
                                                                                    {
                                                                                        Thread.Sleep(2000);
                                                                                        alt = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-stock-info/div/span")).Text;
                                                                                    }
                                                                                }
                                                                            }
                                                                        }

                                                                        entity.qtyStatus = alt.Contains("在庫なし") ? "empty" : alt.Contains("在庫あり") ? "good" : "empty";
                                                                        Thread.Sleep(1000);
                                                                        try
                                                                        {
                                                                            //entity.price = chrome.FindElement(By.ClassName("pdp-price-value")).Text;
                                                                            entity.price = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-pricing/div/div[3]/span")).Text;
                                                                        }
                                                                        catch
                                                                        {
                                                                            try
                                                                            {
                                                                                Thread.Sleep(2000);
                                                                                //entity.price = chrome.FindElement(By.ClassName("pdp-price-value")).Text;
                                                                                entity.price = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-pricing/div/div[3]/span")).Text;
                                                                            }
                                                                            catch
                                                                            {
                                                                                try
                                                                                {
                                                                                    chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                                                    Thread.Sleep(2000);
                                                                                    //entity.price = chrome.FindElement(By.ClassName("pdp-price-value")).Text;
                                                                                    entity.price = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-pricing/div/div[3]/span")).Text;
                                                                                }
                                                                                catch
                                                                                {
                                                                                    try
                                                                                    {
                                                                                        Thread.Sleep(2000);
                                                                                        //entity.price = chrome.FindElement(By.ClassName("pdp-price-value")).Text;
                                                                                        entity.price = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-pricing/div/div[3]/span")).Text;
                                                                                    }
                                                                                    catch
                                                                                    {
                                                                                        Thread.Sleep(2000);
                                                                                        //entity.price = chrome.FindElement(By.ClassName("pdp-price-value")).Text;
                                                                                        entity.price = chrome.FindElement(By.XPath("/html/body/app-root/cx-storefront/main/cx-page-layout/cx-page-slot[1]/app-product-pricing/div/div[3]/span")).Text;
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                        entity.price = entity.price.Replace("¥", string.Empty).Replace(",", string.Empty);
                                                                        Thread.Sleep(1000);
                                                                        string StockTxtbody = chrome.FindElement(By.TagName("body")).Text;
                                                                        if (StockTxtbody.Contains("入荷予定: "))
                                                                        {
                                                                            try
                                                                            {
                                                                                date = chrome.FindElement(By.ClassName("leadtime-text")).Text;
                                                                            }
                                                                            catch
                                                                            {
                                                                                try
                                                                                {
                                                                                    Thread.Sleep(2000);
                                                                                    date = chrome.FindElement(By.ClassName("leadtime-text")).Text;
                                                                                }
                                                                                catch
                                                                                {
                                                                                    try
                                                                                    {
                                                                                        chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                                                        Thread.Sleep(2000);
                                                                                        date = chrome.FindElement(By.ClassName("leadtime-text")).Text;
                                                                                    }
                                                                                    catch
                                                                                    {
                                                                                        try
                                                                                        {
                                                                                            Thread.Sleep(2000);
                                                                                            date = chrome.FindElement(By.ClassName("leadtime-text")).Text;
                                                                                        }
                                                                                        catch
                                                                                        {
                                                                                            Thread.Sleep(2000);
                                                                                            date = chrome.FindElement(By.ClassName("leadtime-text")).Text;
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                        // 入荷予定日がNULLの時
                                                                        if (string.IsNullOrWhiteSpace(date))
                                                                        {
                                                                            entity.stockDate = "2100-02-01";
                                                                            entity.True_StockDate = "項目なし";
                                                                            entity.True_Quantity = alt;
                                                                        }
                                                                        else
                                                                        {
                                                                            if ((!string.IsNullOrWhiteSpace(date)) && alt.Contains("在庫なし"))
                                                                            {
                                                                                string Day = date.Replace("入荷予定:", "").Replace("日後", "").Replace("\r\n", "").Trim();//"入荷予定: 34 日後";
                                                                                string CalDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(int.Parse(Day)).ToString("yyyy-MM-dd");
                                                                                entity.stockDate = CalDate;
                                                                                entity.True_StockDate = date;
                                                                                entity.True_Quantity = alt;
                                                                            }
                                                                            else
                                                                            {
                                                                                entity.stockDate = "2100-02-01";
                                                                                entity.True_StockDate = "項目なし";
                                                                                entity.True_Quantity = alt;

                                                                            }

                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        Thread.Sleep(2000);
                                                                        Stockbody = chrome.FindElement(By.TagName("body")).Text;
                                                                        if (Stockbody.Contains("在庫なし") || Stockbody.Contains("在庫あり"))
                                                                        {

                                                                            counter++;
                                                                            goto label1;
                                                                        }
                                                                        else
                                                                        {
                                                                            entity.qtyStatus = "empty";
                                                                            entity.stockDate = "2100-02-01";
                                                                            entity.price = dt034.Rows[i]["下代"].ToString();
                                                                            entity.True_StockDate = "項目なし";
                                                                            entity.True_Quantity = "項目なし";
                                                                            //fun.Qbei_Inserts(entity);
                                                                            counter++;
                                                                            goto label1;
                                                                        }
                                                                    }
                                                                }
                                                                if (entity.qtyStatus != null)
                                                                {
                                                                    fun.Qbei_Inserts(entity);
                                                                }
                                                                else
                                                                {
                                                                    fun.Qbei_ErrorInsert(34, fun.GetSiteName("034"), "entity.qtyStatus is null!", entity.janCode, entity.orderCode, 5, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "034");
                                                                }
                                                                //fun.Qbei_Inserts(entity);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                fun.Qbei_ErrorInsert(34, fun.GetSiteName("034"), ex.Message, entity.janCode, entity.orderCode, 4, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "034");
                                                                fun.WriteLog(ex, "034-", entity.janCode, entity.orderCode);

                                                                chrome.Quit();
                                                                Environment.Exit(0);
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Thread.Sleep(2000);
                                                        if (Allbody.Contains("Out of stock") || Allbody.Contains("in stock"))
                                                        {
                                                            chrome.Navigate().GoToUrl("https://b2b.shimano.com/bike/jp/ja/product/" + od);
                                                            Thread.Sleep(2000);
                                                        }
                                                        t_counter++;
                                                        goto label2;
                                                    }
                                                }
                                                else
                                                {
                                                    entity.qtyStatus = "empty";
                                                    entity.stockDate = "2100-02-01";
                                                    entity.price = dt034.Rows[i]["下代"].ToString();
                                                    entity.True_StockDate = "項目なし";
                                                    entity.True_Quantity = "項目なし";
                                                    fun.Qbei_Inserts(entity);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            fun.Qbei_ErrorInsert(34, fun.GetSiteName("034"), "Order Code Not Found!", entity.janCode, entity.orderCode, 3, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "034");
                                        }
                                    }
                                }
                                qe.site = 34;
                                qe.flag = 2;
                                qe.starttime = string.Empty;
                                qe.endtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                fun.ChangeFlag(qe);
                                chrome.Quit();
                                Environment.Exit(0);
                            }
                            catch (Exception ex)
                            {
                                fun.Qbei_ErrorInsert(34, fun.GetSiteName("034"), ex.Message, entity.janCode, entity.orderCode, 4, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "034");
                                fun.WriteLog(ex, "034-", entity.janCode, entity.orderCode);
                                chrome.Quit();
                                Environment.Exit(0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        fun.WriteLog(ex.Message, "034-");
                        Environment.Exit(0);
                    }
                    //2023-08-23 End
                }
            }
            catch (Exception ex)
            {
                fun.WriteLog(ex.Message, "034-");
                Environment.Exit(0);
            }
        }
    }
}

using LearnMe.DefineMe;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnMe.InformMe
{
    public class BrowserIM
    {
        public static List<WebBrowser> GetBrowserVersionListForBrowserType(WebBrowserTypeEnum p_browserType)
        {
            List<WebBrowser> r_browserVersionList = new BrowserPM().GetBrowserVersionListForBrowserType(p_browserType);

            return r_browserVersionList;

        }

        public static WebBrowser GetBrowser(WebBrowserTypeEnum p_BrowserType, string p_version)
        {
            return new BrowserPM().GetBrowser(p_BrowserType, p_version);
        }

        public static WebBrowser GetBrowser(int? p_browserId)
        {
            return new BrowserPM().GetBrowser(p_browserId);

        }
    }
}

<%@ Application Language="C#" %>
 
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="System.Web" %>
<script RunAt="server">


    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup

    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs
		Response.Redirect("~/error.htm");//15oct2024
    }

    void Session_Start(object sender, EventArgs e)
    {
	 // Set the HTTPOnly flag for the session cookie 
 HttpCookie sessionCookie = Context.Request.Cookies[Session.SessionID];
  if (sessionCookie != null) { sessionCookie.HttpOnly = true; Context.Response.Cookies.Set(sessionCookie);
 }
        // Code that runs when a new session is started

        //Application.Lock();
        //Application["hit_counter"] = Convert.ToInt32(Application["hit_counter"]) + 1;
        //Application.UnLock();

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

        //Application["daily_hit"] = Convert.ToInt32(Application["daily_hit"])- 1;

    }
    // public static string [] blackList =  {"--", ";--", "/*", "*/", "@@", "varchar", "nvarchar", "alter", "begin", "cursor", "declare", "exec", "execute", "fetch", "insert", "sp_"};

    public static string[] blackList = {    ";--", "/*", "*/", "@@", "varchar", "@@FETCH_STATUS", "nvarchar", "0x44004", "FETCH NEXT FROM", "cursor", "exec ", "execute", "EXECUTE  (", "<script", "</", "%27", "%3b", "%3c", "%3d", "%3e", "%29", "%28", "%20" };

    //The utility method that performs the blacklist comparisons
    //You can change the error handling, and error redirect location to whatever makes sense for your site.
    private void CheckInput(string parameter)
    {
        CompareInfo comparer = CultureInfo.InvariantCulture.CompareInfo;

        for (int i = 0; i <= blackList.Length - 1; i++)
        {
            if (comparer.IndexOf(parameter, blackList[i], CompareOptions.IgnoreCase) >= 0)
            {

                //Handle the discovery of suspicious Sql characters here
                //
                //generic error page on your site
                Response.Redirect("~/error.htm?" + blackList[i].ToString());
            }
        }
    }


    void Application_BeginRequest(object sender, EventArgs e)
    {
	 //CSP
	 //HttpContext.Current.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; script-src 'self' http://52.140.197.117/aqcs-web; object-src //'none';");
	 
    // Example: Clear a cookie named "MyCookie"
        if (Request.Cookies["MyCookie"] != null)
        {
            // Set the cookie's expiration date to a past date to delete it
            HttpCookie myCookie = new HttpCookie("MyCookie")
            {
                Expires = DateTime.Now.AddDays(-1)
            };
            Response.Cookies.Add(myCookie);
        }

        var app = sender as HttpApplication;
        if (app != null && app.Context != null)
        {
            app.Context.Response.Headers.Remove("Server");
        }
     // Check if the response is about to add a cookie
        // Example: Disable a cookie named "MyCookie"
        if (Response.Cookies["MyCookie"] != null)
        {
            Response.Cookies.Remove("MyCookie");
        }




        foreach (string key in Request.QueryString)
        {
            CheckInput(Request.QueryString[key]);
        }
        foreach (string key in Request.Form)
        {
            CheckInput(Request.Form[key]);
        }
        foreach (string key in Request.Cookies)
        {
            CheckInput(Request.Cookies[key].Value);
        }

    }

    protected void Application_PreSendRequestHeaders()
 {
     string CookiePath = ConfigurationManager.AppSettings["UserDefiniedCookiePathFilter"];
     Response.AppendHeader("Set-Cookie", "path=" + CookiePath);
     Response.Headers.Remove("Server");
     Response.AddHeader("Server", "ADB-Server");

 }


</script>

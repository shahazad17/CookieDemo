using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cookie_Demo
{
    public partial class CookieCounter : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) // run only first time page loads
            {
                if (Request.Cookies["counter"] != null)
                {
                    // Fetch existing cookie
                    int fetchCntr = int.Parse(Request.Cookies["counter"].Value);
                    fetchCntr++;
                    lblCounter.Text = "This is your visit no: " + fetchCntr;

                    // Update cookie
                    HttpCookie counter = new HttpCookie("counter", fetchCntr.ToString());
                    Response.Cookies.Add(counter);
                }
                else
                {
                    // Create new cookie
                    int cntr = 1;
                    lblCounter.Text = "This is your First Visit .. ";
                    HttpCookie counter = new HttpCookie("counter", cntr.ToString());
                    Response.Cookies.Add(counter);
                }
            }
        }

        protected void btnIncrement_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["counter"] != null)
            {
                int fetchCntr = int.Parse(Request.Cookies["counter"].Value);
                fetchCntr++;
                lblCounter.Text = "This is your visit no: " + fetchCntr;

                HttpCookie counter = new HttpCookie("counter", fetchCntr.ToString());
                Response.Cookies.Add(counter);
            }
            else
            {
                int cntr = 1;
                lblCounter.Text = "This is your First Visit .. ";
                HttpCookie counter = new HttpCookie("counter", cntr.ToString());
                Response.Cookies.Add(counter);
            }
        }
    }
    }
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btncount_Click(object sender, EventArgs e)
        {
            //count += 1;
            //lblcount.Text = "hit count:" + count;

            //VIEW STATE-------------------------

            if (ViewState["count"] == null)
            {
                count = 1;
                ViewState["count"] = count;
            }
            else
            {
                count = (int)ViewState["count"];
                count += 1;
                ViewState["count"] = count;
                lblcount.Text= "hit count:" + count;
            }


        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            ViewState["userid"] = TextBox1.Text;
            ViewState["password"] = TextBox2.Text;
            TextBox1.Text = TextBox2.Text= string.Empty;
        }

        protected void btnrestore_Click(object sender, EventArgs e)
        {
            TextBox1.Text = ViewState["userid"].ToString();
            TextBox2.Text = ViewState["password"].ToString();
        }
    }
}
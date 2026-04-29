using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace WebApplication12
{
    public partial class login2 : System.Web.UI.Page
    {
        Bclass objb=new Bclass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void brbsub_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text;
            string password = txtpassword.Text;
            objb.inserdata(username, password);

        }
    }
}
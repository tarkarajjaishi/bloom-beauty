using System;
using System.Web.UI;

namespace BloomBeauty.Controls
{
    public partial class HeaderBanner : UserControl
    {
        public string Title
        {
            get { return litTitle.Text; }
            set { litTitle.Text = value; }
        }

        public string Subtitle
        {
            get { return litSubtitle.Text; }
            set { litSubtitle.Text = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}

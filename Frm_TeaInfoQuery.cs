using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class Frm_TeaInfoQuery : Form
    {
        public Frm_TeaInfoQuery()
        {
            InitializeComponent();
        }

        protected void DataBind_TeaInfo(string sqlstr)
        {
            DataTable dt = DataWork.DataQuery(sqlstr);
            lv_TeaInfo.Items.Clear(); //先清空列表视图控件中现有行
            foreach (DataRow dr in dt.Rows)
            {
                ListViewItem myitem = new ListViewItem(dr["TeaID"].ToString()); //饮品编号
                myitem.SubItems.Add(dr["TeaName"].ToString()); //饮品名称
                myitem.SubItems.Add(dr["Price_Small"].ToString()); //价格(小)
                myitem.SubItems.Add(dr["Price_Medium"].ToString()); //价格(中)
                myitem.SubItems.Add(dr["Price_Large"].ToString()); //价格(大)
                switch (dr["Status"].ToString()) //状态
                {
                    case "1": myitem.SubItems.Add("在售"); break;
                    case "2": myitem.SubItems.Add("售完"); break;
                    case "3": myitem.SubItems.Add("停售"); break;
                    default: break;
                }
                myitem.SubItems.Add(dr["TeaImage"].ToString()); //图片路径
                lv_TeaInfo.Items.Add(myitem);
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            string sqlstr = "select * from Tea_Info where 1=1 ";
            if (chb_Price_Small.Checked && txt_Price_Small.Text.Trim() != "")
            { //判断=,<,>
                switch (cbb_Price_Small.SelectedIndex)
                {
                    case 0: sqlstr += string.Format(" and Price_Small = {0} ", txt_Price_Small.Text); break;
                    case 1: sqlstr += string.Format(" and Price_Small < {0} ", txt_Price_Small.Text); break;
                    case 2: sqlstr += string.Format(" and Price_Small > {0} ", txt_Price_Small.Text); break;
                }
            }
            if (chb_Price_Medium.Checked && txt_Price_Medium.Text.Trim() != "")
{
                //判断=,<,>
                switch (cbb_Price_Medium.SelectedIndex)
                {
                    case 0: sqlstr += string.Format(" and Price_Medium = {0} ", txt_Price_Medium.Text); break;
                    case 1: sqlstr += string.Format(" and Price_Medium < {0} ", txt_Price_Medium.Text); break;
                    case 2: sqlstr += string.Format(" and Price_Medium > {0} ", txt_Price_Medium.Text); break;
                }
            }
            if (chb_Price_Large.Checked && txt_Price_Large.Text.Trim() != "")
{
                //判断=,<,>
                switch (cbb_Price_Large.SelectedIndex)
                {
                    case 0: sqlstr += string.Format(" and Price_Large = {0} ", txt_Price_Large.Text); break;
                    case 1: sqlstr += string.Format(" and Price_Large < {0} ", txt_Price_Large.Text); break;
                    case 2: sqlstr += string.Format(" and Price_Large > {0} ", txt_Price_Large.Text); break;
                }
            }

            DataBind_TeaInfo(sqlstr);

        }

        private void Frm_TeaInfoQuery_Load(object sender, EventArgs e)
        {
            DataBind_TeaInfo("select * from Tea_Info where 1=1 ");
        }
    }
}

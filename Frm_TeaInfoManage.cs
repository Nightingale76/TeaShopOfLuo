using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TeaShopMIS
{
    public partial class Frm_TeaInfoManage : Form
    {
        string teaid;

        public Frm_TeaInfoManage()
        {
            InitializeComponent();
        }
        private void Frm_TeaInfoManage_Load(object sender, EventArgs e)
        {
            DataBind_TeaInfo(); //加载饮品信息
        }
        protected void DataBind_TeaInfo()
        {
            try
            {
                string sqlstr = "select * from Tea_Info";
                DataTable dt = DataWork.DataQuery(sqlstr);
                lv_TeaInfo.Items.Clear();

                foreach (DataRow dr in dt.Rows)
                {
                    ListViewItem myitem = new ListViewItem(dr["TeaID"].ToString());
                    myitem.SubItems.Add(dr["TeaName"].ToString());
                    myitem.SubItems.Add(dr["Price_Small"].ToString());
                    myitem.SubItems.Add(dr["Price_Medium"].ToString());
                    myitem.SubItems.Add(dr["Price_Large"].ToString());
                    switch (dr["Status"].ToString())
                    {
                        case "1":
                            myitem.SubItems.Add("在售");
                            break;
                        case "2":
                            myitem.SubItems.Add("售完");
                            break;
                        case "3":
                            myitem.SubItems.Add("停售");
                            break;
                        default:
                            myitem.SubItems.Add("未知");
                            break;
                    }
                    myitem.SubItems.Add(dr["TeaImage"].ToString());
                    lv_TeaInfo.Items.Add(myitem);
                }
                //// 显示实际添加到ListView的项数
                //MessageBox.Show("ListView 中共有 " + lv_TeaInfo.Items.Count + " 项");
                //// 强制刷新ListView
                //lv_TeaInfo.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据绑定出错：" + ex.Message);
            }
        }

        private void btn_SelectImage_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "图片文件(*.jpg;*.png)|*.jpg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog1.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string teaName = txt_TeaName.Text.Trim();
            string teaImage = pictureBox1.ImageLocation;
            //string price_Small = txt_Price_Small.Text.Trim();
            //string price_Medium = txt_Price_Medium.Text.Trim();
            //string price_Large = txt_Price_Large.Text.Trim();
            int status = cbb_Status.SelectedIndex + 1;  //状态(1在售, 2售完, 3:停售）

            // 先转换价格为数值类型
            decimal priceSmall = decimal.Parse(txt_Price_Small.Text.Trim());
            decimal priceMedium = decimal.Parse(txt_Price_Medium.Text.Trim());
            decimal priceLarge = decimal.Parse(txt_Price_Large.Text.Trim());

            if (teaName == "")
            {
                lbl_Note.Text = "饮品名称不能为空！";
                lbl_Note.ForeColor = Color.Red;
                txt_TeaName.Focus();
            }
            else if (lbl_Operation.Text == "添加")
            {
                string sqlstr = string.Format("insert into Tea_Info values('{0}','{1}',{2},{3},{4},{5})", teaName, teaImage, priceSmall, priceMedium, priceLarge, status);
                int i = DataWork.DataExcute(sqlstr);
                //string sqlstr = string.Format("insert into Tea_Info values('{0}','{1}', {2},{3},{4},{5})", teaName, teaImage, price_Small, price_Medium, price_Large, status);
                //int i = DatawWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "饮品信息添加成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    DataBind_TeaInfo();
                    ClearTextBox();
                }
                else
                {
                    lbl_Note.Text = "饮品信息添加失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
            else if (lbl_Operation.Text == "修改")
            {
                //int teaIdInt = 0;
                //int.TryParse(teaid, out teaIdInt);
                string sqlstr = string.Format("update Tea_Info set TeaName='{0}', TeaImage='{1}',Price_Small ={2}, Price_Medium ={3}, Price_Large ={4}, Status ={5} where TeaID = {6}",
                teaName, teaImage, priceSmall, priceMedium, priceLarge, status, teaid);
                int i = DataWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "饮品信息修改成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    ClearTextBox();
                    DataBind_TeaInfo();
                }
                else
                {
                    lbl_Note.Text = "饮品信息修改失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
        }

        protected void ClearTextBox()
        {
            txt_TeaName.Text = "";
            pictureBox1.ImageLocation = "";
            txt_Price_Medium.Text = "0";
            txt_Price_Small.Text = "0";
            txt_Price_Large.Text = "0";
            cbb_Status.SelectedIndex = 0;
            lbl_Operation.Text = "添加";
            teaid = ""; // 添加这一行重置teaid
        }



        private void lv_TeaInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_TeaInfo.SelectedItems.Count > 0)
            {
                ListViewItem myitem = lv_TeaInfo.SelectedItems[0];

                //if (int.TryParse(myitem.SubItems[0].Text, out teaid))
                //{
                //    // 转换成功，teaid 包含转换后的值
                //}
                //else
                //{
                //    // 转换失败，处理错误情况
                //    teaid = 0; // 或其他默认值
                //}

                teaid = myitem.SubItems[0].Text;//全局变量
                string str= string.Format("select * from Tea_Info where TeaID={0}", teaid);
                DataTable dt=DataWork.DataQuery(str);

                if(dt.Rows.Count>0)
                {
                    txt_TeaName.Text = dt.Rows[0]["TeaName"].ToString();
                        //myitem.SubItems[1].Text;
                    txt_Price_Small.Text = dt.Rows[0]["Price_Small"].ToString();
                        //myitem.SubItems[2].Text;
                    txt_Price_Medium.Text = dt.Rows[0]["Price_Medium"].ToString();
                        //myitem.SubItems[3].Text;
                    txt_Price_Large.Text = dt.Rows[0]["Price_Large"].ToString();
                    //myitem.SubItems[4].Text;

                    //switch (myitem.SubItems[5].Text)
                    //{
                    //    case "在售":
                    //        cbb_Status.SelectedIndex = 0;
                    //        break;
                    //    case "售完":
                    //        cbb_Status.SelectedIndex = 1;
                    //        break;
                    //    case "停售":
                    //        cbb_Status.SelectedIndex = 2;
                    //        break;
                    //    default:
                    //        cbb_Status.SelectedIndex = 0;
                    //        break;
                    //}
                    //cbb_Status.SelectedIndex = dt.Rows[0]["Status"] - 1;
                    int statusValue = Convert.ToInt32(dt.Rows[0]["Status"]);
                    cbb_Status.SelectedIndex = statusValue - 1;
                    pictureBox1.ImageLocation = dt.Rows[0]["TeaImage"].ToString();
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    lbl_Operation.Text = "修改";
                }
            }
        }

        private void btn_OnSale_Click(object sender, EventArgs e)
        {
            if (teaid == "")
            {
                MessageBox.Show("请先选择要设置的饮品信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要设置该饮品为“在售”吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update Tea_Info set Status = 1 where TeaID = {0}", teaid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "饮品状态成功修改为“在售” ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_TeaInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "饮品状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_Soldout_Click(object sender, EventArgs e)
        {
            if (teaid == "")
            {
                MessageBox.Show("请先选择要设置的饮品信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要设置该饮品为“售完”吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update Tea_Info set Status = 2 where TeaID = {0}", teaid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "饮品状态成功修改为“售完” ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_TeaInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "饮品状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_Discontinued_Click(object sender, EventArgs e)
        {
            if (teaid == "")
            {
                MessageBox.Show("请先选择要设置的饮品信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要设置该饮品为“停售”吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update Tea_Info set Status = 3 where TeaID = {0}", teaid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "饮品状态成功修改为“停售” ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_TeaInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "饮品状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (teaid == "")
            {
                MessageBox.Show("请先选择要设置的饮品信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要删除选中的饮品信息？ ", "删除提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("delete from Tea_Info where TeaID = {0}", teaid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "饮品信息删除成功！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_TeaInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "饮品信息删除失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void txt_Price_Medium_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果输入的不是数字，也不是退格键，也不是回车键
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true; //不接受此输入，即输入无效
            }
        }

        private void txt_Price_Small_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true; //不接受此输入，即输入无效
            }
        }

        private void txt_Price_Large_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true; //不接受此输入，即输入无效
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            ClearTextBox(); //调用函数，清空各控件
            lbl_Operation.Text = "添加";
            lbl_Note.Text = "";
            teaid = "";
        }
    }
}

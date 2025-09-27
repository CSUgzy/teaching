using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MySql.Data.MySqlClient;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetCharts()
        {
            ArrayList xAxisData = new ArrayList();
            ArrayList yAxisData = new ArrayList();
            System.Data.DataTable dt = new System.Data.DataTable();
            var table = GetDataTable("select loupanname,danjia from qingdao3 order by danjia desc LIMIT 8");//此处是sql语句
            for (int i = 0; i < table.Rows.Count; i++)
            {
                yAxisData.Add(table.Rows[i].ItemArray[1]);//提取出我们要的部分存入到数组中
                xAxisData.Add(table.Rows[i].ItemArray[0]);
            }
            var result = new
            {
                name = xAxisData,
                num = yAxisData
            };
            return Json(result, JsonRequestBehavior.AllowGet);//返回JSON数据

        }


        private DataTable GetDataTable(string sql)
        {
            //连接数据库
            string config = "server=127.0.0.1; user=root; password=66688888; database=spiderdata; port=3306; charset=utf8;";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(config))
                {
                    //打开数据库连接
                    conn.Open();

                }
            }
            catch (Exception ex)
            {
                this.Response.Write("<script language='javascript'>alert('连接失败！')</script>");
            }
            //创建SqlDataAdapter对象并执行sql语句
            MySqlDataAdapter sda = new MySqlDataAdapter(sql, config);
            DataTable dt = new DataTable();
            //将数据填充到数据表中
            sda.Fill(dt);
            dt.Dispose();
            return dt;
        }
    }
}
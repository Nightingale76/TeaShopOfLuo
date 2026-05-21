namespace TeaShopMIS
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Application.Run(new Frm_TeaInfoManage());//饮品信息管理
            Application.Run(new Frm_Login());//登录
            //Application.Run(new Frm_MemberInfoManage());//会员信息管理
            //Application.Run(new Frm_UserInfoManage()); //用户信息管理
        }
    }
}
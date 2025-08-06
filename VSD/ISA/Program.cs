namespace VSD
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            //Application.Run(new ISA.FrmImportDetail());
            //Application.Run(new ISA.FrmProduct());
            //Application.Run(new ISA.FrmInvoiceDetail());
            //Application.Run(new ISA.FrmCustomer());
            Application.Run(new ISA.Dashbord());
        }
    }
}

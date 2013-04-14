using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using ServicosdeDados;

public partial class _Default : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void bAtualizar_Click(object sender, EventArgs e)
    {
        OrderData od = new OrderData();
        TesteDataSet tds = od.PegarNotaFiscal(1);
        Servicos svr = new Servicos();
        svr.AtualizarValor("MARCIUS CARNEIRO BEZERRA");
    }
}

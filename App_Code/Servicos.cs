using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.EnterpriseServices;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Servicos
/// </summary>
/// 

namespace ServicosdeDados
{

    public class OrderData
    {
        private string ConnString;

        public OrderData()
        {
            //Obtem a string de conexão criptografada e atribue a ConnString
            ConnString = "";
        }

        public DataSet PegarNotasFiscais()
        {
            //Retorna um DataSet com os dados de NFs
            return null;
        }

        public TesteDataSet PegarNotaFiscal(int Codigo)
        {
            //Pega um registro em um Schema definido
            return null;
        }

        public void AtualizarNF(DataSet NfModificada)
        {
            //Altera o banco de dados baseado nas propriedades de
            //NfModificada
        }
    }
    [Transaction(TransactionOption.Required)]
    public class Servicos : ServicedComponent
    {
        public void AtualizarValor(string novoValor)
        {
            SqlConnection cn =
                new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\Teste.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            cn.Open();
            SqlCommand cmd = new SqlCommand("inser into registros (nome) values (@nome)", cn);
            cmd.Parameters.Add("@nome", SqlDbType.VarChar);
            cmd.Parameters["@nome"].Value = novoValor;
            try
            {
                cmd.ExecuteNonQuery();
                ContextUtil.SetComplete();
            }
            catch
            {
                ContextUtil.SetAbort();
            }
            cn.Close();

        }

        public Servicos()
        {
            //
            //
            // TODO: Add constructor logic here
            //
        }
    }
}

using Dapper;
using Microsoft.Data.SqlClient;
using SistemaProdutos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaProdutos.Repositorios
{
    public class RepositorioProduto
    {
        public void Salvar(Produto produto)
        {
            //Conectando no banco de dados
            using (var connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDProdutos;Integrated Security=True;"))
            {
                //Escrever o comando SQL para inserir os dados do produto no banco
                var sql = """
                        INSERT INTO PRODUTOS(ID, NOME, PRECO, QUANTIDADE, DATAHORACADASTRO, CATEGORIA, STATUS)
                        VALUES(@Id, @Nome, @Preco, @Quantidade, @DataHoraCadastro, @Categoria, @Status)
                    """;

                //Executar o comando SQL no banco de dados
                connection.Execute(sql, produto);
            }
        }
    }
}

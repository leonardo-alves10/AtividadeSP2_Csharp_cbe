using System;
using Atividade;

namespace Atividade
{
    
}

    
class Programa
{
    

    
        
   public static void Main(string[] args)
     {
            
      Console.WriteLine("Informar Nome");
      string Nome = Console.ReadLine();
      Console.WriteLine("informar Endereco");
      string Endereco = Console.ReadLine();
      
      Console.WriteLine("Pessoa Fisica (f) ou Juridica (j)");
      string tipo = Console.ReadLine();
 
      if(tipo == "f")
     {
        PessoaFisica pf = new PessoaFisica();

        pf.Nome = Nome;
        pf.Endereco = Endereco; 

        Console.WriteLine("Informar CPF");
        pf.Cpf = Console.ReadLine();
        Console.WriteLine("Informar Rg");
        pf.Rg = Console.ReadLine();
        Console.WriteLine("");
        pf.Valor = float.Parse(Console.ReadLine());

       pf.PagarImposto(pf.Valor);

       Console.WriteLine("nome:" + pf.Nome);
       Console.WriteLine("Endereço: " + pf.Endereco);
       Console.WriteLine("cpf:" + pf.Cpf);
       Console.WriteLine("Rg: " + pf.Rg);
       Console.WriteLine("valor de compra:" + pf.Valor.ToString("c"));
       Console.WriteLine("valor de Imposto: "+ pf.ValorImposto.ToString("c"));



     }
      else if (tipo == "j")
     {
         PessoaJuridica pj = new PessoaJuridica();

         pj. Nome = Nome;
         pj.Endereco = Endereco;

         Console.WriteLine("Informar Cnpj");
         pj.Cnpj = Console.ReadLine();
         Console.WriteLine("Informar ie");
         pj.Ie = Console.ReadLine();

         Console.WriteLine ("Informar valor da compra"); 
         pj.Valor = float.Parse(Console.ReadLine());

         pj.PagarImposto(pj.Valor);
         
         Console.WriteLine("Nome: " + pj.Nome);
         Console.WriteLine("Endereco: " + pj.Endereco);
         Console.WriteLine("Cpf: " + pj.Cnpj);
         Console.WriteLine("Rg: " + pj.Ie);
         Console.WriteLine("valor de compra: " + pj.Valor.ToString("c"));
         Console.WriteLine("valor de Imposto:" + pj.ValorImposto.ToString("c"));
         Console.WriteLine("Total a pagar: " + pj.Total.ToString("c"));


     }

     else
     {
         Console.WriteLine("valor informado de forma incorreta");


     }

    }



}
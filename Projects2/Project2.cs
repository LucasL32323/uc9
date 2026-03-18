using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using xunit;

namespace Teste_Calc2
{
    public class Test2
    {

        private readonly _Imposto calc = new imposto();
        [Fact]
        public void Test_Imposto(){

        
        Console.WriteLine("Digite a quantidade para calcular a quantidade de imposto total a ser pago:");
        double qtd = double.Parse(Console.ReadLine());
        double imposto = qtd *0.20;

        }
    }
}
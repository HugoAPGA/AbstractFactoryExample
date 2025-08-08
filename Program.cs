using AbstractFactoryExample.ConcreteFactory;
using AbstractFactoryExample.Interfaces;
using System;

namespace AbstractFactoryExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITelemovel nokiaTelemovel = new Nokia();
            TelemovelClient nokiaClient = new TelemovelClient(nokiaTelemovel);

            Console.WriteLine("************** NOKIA **************");
            Console.WriteLine(nokiaClient.BuscarSmartPhoneMedeloDetalhes());
            Console.WriteLine(nokiaClient.BuscarNormalPhoneMedeloDetalhes());

            ITelemovel samsungTelemovel = new Samsung();
            TelemovelClient samsungClient = new TelemovelClient(samsungTelemovel);

            Console.WriteLine("************** SAMSUNG **************");
            Console.WriteLine(samsungClient.BuscarSmartPhoneMedeloDetalhes());
            Console.WriteLine(samsungClient.BuscarNormalPhoneMedeloDetalhes());

            Console.ReadKey();
        }
    }
}

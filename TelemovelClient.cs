using AbstractFactoryExample.Interfaces;

namespace AbstractFactoryExample
{
    /// <summary>
    /// Client
    /// </summary>
    public class TelemovelClient
    {
        ISmartPhone smartPhone;
        INormalPhone normalPhone;

        public TelemovelClient(ITelemovel telemovelfactory)
        {
            smartPhone = telemovelfactory.BuscarSmartPhone();
            normalPhone = telemovelfactory.BuscarNormalPhone();
        }

        public string BuscarSmartPhoneMedeloDetalhes()
        {
            return smartPhone.BuscarDetalhesModelo();
        }
        public string BuscarNormalPhoneMedeloDetalhes()
        {
            return normalPhone.BuscarDetalhesModelo();
        }
    }
}

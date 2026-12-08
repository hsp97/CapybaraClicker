public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{

    void ICurrencyRepository.Save(Currency balance)
    {
        throw new System.NotImplementedException();
    }

    Currency ICurrencyRepository.Load(CurrencyType type)
    {
        throw new System.NotImplementedException();
    }

    void IUpgradeRepository.Save(Upgrade upgrade)
    {
        throw new System.NotImplementedException();
    }

    Upgrade IUpgradeRepository.Load(UpgradeSpec spec)
    {
        throw new System.NotImplementedException();
    }
}
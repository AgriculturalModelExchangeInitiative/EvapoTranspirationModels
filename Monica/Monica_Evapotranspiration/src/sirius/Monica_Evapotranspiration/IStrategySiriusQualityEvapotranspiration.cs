using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SiriusQualityEvapotranspiration.DomainClass
{
    public interface IStrategySiriusQualityEvapotranspiration : IStrategy
    {
        void Estimate( EvapotranspirationState s, EvapotranspirationState s1, EvapotranspirationRate r, EvapotranspirationAuxiliary a, EvapotranspirationExogenous ex);

        string TestPreConditions( EvapotranspirationState s, EvapotranspirationState s1, EvapotranspirationRate r, EvapotranspirationAuxiliary a, EvapotranspirationExogenous ex, string callID);

        string TestPostConditions( EvapotranspirationState s, EvapotranspirationState s1, EvapotranspirationRate r, EvapotranspirationAuxiliary a, EvapotranspirationExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
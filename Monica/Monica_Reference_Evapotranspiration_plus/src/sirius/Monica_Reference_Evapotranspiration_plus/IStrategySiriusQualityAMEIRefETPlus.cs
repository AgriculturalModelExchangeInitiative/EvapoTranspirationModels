using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SiriusQualityAMEIRefETPlus.DomainClass
{
    public interface IStrategySiriusQualityAMEIRefETPlus : IStrategy
    {
        void Estimate( AMEIRefETPlusState s, AMEIRefETPlusState s1, AMEIRefETPlusRate r, AMEIRefETPlusAuxiliary a, AMEIRefETPlusExogenous ex);

        string TestPreConditions( AMEIRefETPlusState s, AMEIRefETPlusState s1, AMEIRefETPlusRate r, AMEIRefETPlusAuxiliary a, AMEIRefETPlusExogenous ex, string callID);

        string TestPostConditions( AMEIRefETPlusState s, AMEIRefETPlusState s1, AMEIRefETPlusRate r, AMEIRefETPlusAuxiliary a, AMEIRefETPlusExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
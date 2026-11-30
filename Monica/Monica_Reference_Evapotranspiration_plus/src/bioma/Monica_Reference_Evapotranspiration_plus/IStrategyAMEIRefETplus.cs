using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace AMEIRefETplus.DomainClass
{
    public interface IStrategyAMEIRefETplus : IStrategy
    {
        void Estimate( AMEIRefETplusState s, AMEIRefETplusState s1, AMEIRefETplusRate r, AMEIRefETplusAuxiliary a, AMEIRefETplusExogenous ex);

        string TestPreConditions( AMEIRefETplusState s, AMEIRefETplusState s1, AMEIRefETplusRate r, AMEIRefETplusAuxiliary a, AMEIRefETplusExogenous ex, string callID);

        string TestPostConditions( AMEIRefETplusState s, AMEIRefETplusState s1, AMEIRefETplusRate r, AMEIRefETplusAuxiliary a, AMEIRefETplusExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
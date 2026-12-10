using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SticsPriestleyTaylor.DomainClass
{
    public interface IStrategySticsPriestleyTaylor : IStrategy
    {
        void Estimate( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex);

        string TestPreConditions( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex, string callID);

        string TestPostConditions( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
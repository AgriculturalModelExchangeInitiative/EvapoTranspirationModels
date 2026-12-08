using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SiriusQualitySticsPriestleyTaylor.DomainClass
{
    public interface IStrategySiriusQualitySticsPriestleyTaylor : IStrategy
    {
        void Estimate( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex);

        string TestPreConditions( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex, string callID);

        string TestPostConditions( SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
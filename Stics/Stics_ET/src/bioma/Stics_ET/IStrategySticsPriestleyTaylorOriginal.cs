using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SticsPriestleyTaylorOriginal.DomainClass
{
    public interface IStrategySticsPriestleyTaylorOriginal : IStrategy
    {
        void Estimate( SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex);

        string TestPreConditions( SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex, string callID);

        string TestPostConditions( SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
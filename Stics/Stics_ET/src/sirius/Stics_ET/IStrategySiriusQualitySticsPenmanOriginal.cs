using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SiriusQualitySticsPenmanOriginal.DomainClass
{
    public interface IStrategySiriusQualitySticsPenmanOriginal : IStrategy
    {
        void Estimate( SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex);

        string TestPreConditions( SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex, string callID);

        string TestPostConditions( SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
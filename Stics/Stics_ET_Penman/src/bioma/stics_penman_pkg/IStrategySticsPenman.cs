using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SticsPenman.DomainClass
{
    public interface IStrategySticsPenman : IStrategy
    {
        void Estimate( SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex);

        string TestPreConditions( SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex, string callID);

        string TestPostConditions( SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
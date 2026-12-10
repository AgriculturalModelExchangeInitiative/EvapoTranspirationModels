using System;
using CRA.AgroManagement;
using CRA.ModelLayer.Strategy;
namespace SticsPenmanStd.DomainClass
{
    public interface IStrategySticsPenmanStd : IStrategy
    {
        void Estimate( SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex);

        string TestPreConditions( SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex, string callID);

        string TestPostConditions( SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex, string callID);

        void SetParametersDefaultValue();
    }
}
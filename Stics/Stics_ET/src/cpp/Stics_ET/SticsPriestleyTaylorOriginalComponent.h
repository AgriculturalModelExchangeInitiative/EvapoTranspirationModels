#include "PsychrometricConstant.h"
#include "SlopeSaturationVapourPressure.h"
#include "NetRadiationEquilibrium.h"
#include "EquilibriumEvaporation.h"
#include "PriestleyTaylorPotentialET.h"

namespace Stics_ET {
class SticsPriestleyTaylorOriginalComponent
{
    private:
        double atmosphericPressure ;
        double albedo ;
        double latentHeat ;
        double transmissionCoefficient ;
        double netLongwaveConstant ;
        double alphaPT ;
    public:
        SticsPriestleyTaylorOriginalComponent();
        SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent& copy);
        void Calculate_Model(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex);
        void Init(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex);
        double getatmosphericPressure();
        void setatmosphericPressure(double _atmosphericPressure);
        double getalbedo();
        void setalbedo(double _albedo);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double gettransmissionCoefficient();
        void settransmissionCoefficient(double _transmissionCoefficient);
        double getnetLongwaveConstant();
        void setnetLongwaveConstant(double _netLongwaveConstant);
        double getalphaPT();
        void setalphaPT(double _alphaPT);

        PsychrometricConstant _PsychrometricConstant;
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure;
        NetRadiationEquilibrium _NetRadiationEquilibrium;
        EquilibriumEvaporation _EquilibriumEvaporation;
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET;

};
}

#include "PsychrometricConstantFromLatentHeat.h"
#include "SlopeSaturationVapourPressure.h"
#include "NetRadiationEquilibrium.h"
#include "EquilibriumEvaporation.h"
#include "PriestleyTaylorPotentialET.h"

namespace Stics_ET {
class SticsPriestleyTaylorComponent
{
    private:
        double latentHeat ;
        double albedo ;
        double transmissionCoefficient ;
        double netLongwaveConstant ;
        double alphaPT ;
    public:
        SticsPriestleyTaylorComponent();
        SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent& copy);
        void Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex);
        void Init(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double getalbedo();
        void setalbedo(double _albedo);
        double gettransmissionCoefficient();
        void settransmissionCoefficient(double _transmissionCoefficient);
        double getnetLongwaveConstant();
        void setnetLongwaveConstant(double _netLongwaveConstant);
        double getalphaPT();
        void setalphaPT(double _alphaPT);

        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat;
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure;
        NetRadiationEquilibrium _NetRadiationEquilibrium;
        EquilibriumEvaporation _EquilibriumEvaporation;
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET;

};
}

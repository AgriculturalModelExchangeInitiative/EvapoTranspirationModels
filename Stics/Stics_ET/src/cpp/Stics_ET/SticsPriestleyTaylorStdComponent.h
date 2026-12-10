#include "NetRadiationEquivalentEvaporation.h"
#include "PsychrometricConstantFromLatentHeat.h"
#include "EquilibriumEvaporation.h"
#include "PriestleyTaylorPotentialET.h"

namespace Stics_ET {
class SticsPriestleyTaylorStdComponent
{
    private:
        double latentHeat ;
        double alphaPT ;
    public:
        SticsPriestleyTaylorStdComponent();
        SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent& copy);
        void Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex);
        void Init(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double getalphaPT();
        void setalphaPT(double _alphaPT);

        NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation;
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat;
        EquilibriumEvaporation _EquilibriumEvaporation;
        PriestleyTaylorPotentialET _PriestleyTaylorPotentialET;

};
}

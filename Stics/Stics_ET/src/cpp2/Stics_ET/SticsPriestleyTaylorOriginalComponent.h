#include "PsychrometricConstant.h"
#include "SlopeSaturationVapourPressure.h"
#include "NetRadiationEquilibrium.h"
#include "EquilibriumEvaporation.h"
#include "PriestleyTaylorPotentialET.h"

namespace Stics_ET {
class SticsPriestleyTaylorOriginalComponent
{
private:
    double atmosphericPressure{1000.0};
    double albedo{0.20};
    double latentHeat{2.5};
    double transmissionCoefficient{0.72};
    double netLongwaveConstant{0.9504};
    double alphaPT{1.26};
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
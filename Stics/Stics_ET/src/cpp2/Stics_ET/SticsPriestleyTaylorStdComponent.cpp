#include "SticsPriestleyTaylorStdComponent.h"
using namespace Stics_ET;
SticsPriestleyTaylorStdComponent::SticsPriestleyTaylorStdComponent()
{
       
}


double SticsPriestleyTaylorStdComponent::getlatentHeat(){ return this->latentHeat; }
double SticsPriestleyTaylorStdComponent::getalphaPT(){ return this->alphaPT; }

void SticsPriestleyTaylorStdComponent::setlatentHeat(double _latentHeat)
{
    _NetRadiationEquivalentEvaporation.setlatentHeat(_latentHeat);
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
}
void SticsPriestleyTaylorStdComponent::setalphaPT(double _alphaPT)
{
    _PriestleyTaylorPotentialET.setalphaPT(_alphaPT);
}
void SticsPriestleyTaylorStdComponent::Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex)
{
    _NetRadiationEquivalentEvaporation.Calculate_Model(s, s1, r, a, ex);
    _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
    _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
    _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPriestleyTaylorStdComponent::SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent& toCopy)
{
    latentHeat = toCopy.getlatentHeat();
    alphaPT = toCopy.getalphaPT();
}
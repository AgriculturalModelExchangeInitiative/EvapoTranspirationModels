#include "SticsPriestleyTaylorOriginalComponent.h"
using namespace Stics_ET;
SticsPriestleyTaylorOriginalComponent::SticsPriestleyTaylorOriginalComponent()
{
       
}


double SticsPriestleyTaylorOriginalComponent::getatmosphericPressure(){ return this->atmosphericPressure; }
double SticsPriestleyTaylorOriginalComponent::getalbedo(){ return this->albedo; }
double SticsPriestleyTaylorOriginalComponent::getlatentHeat(){ return this->latentHeat; }
double SticsPriestleyTaylorOriginalComponent::gettransmissionCoefficient(){ return this->transmissionCoefficient; }
double SticsPriestleyTaylorOriginalComponent::getnetLongwaveConstant(){ return this->netLongwaveConstant; }
double SticsPriestleyTaylorOriginalComponent::getalphaPT(){ return this->alphaPT; }

void SticsPriestleyTaylorOriginalComponent::setatmosphericPressure(double _atmosphericPressure)
{
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
}
void SticsPriestleyTaylorOriginalComponent::setalbedo(double _albedo)
{
    _NetRadiationEquilibrium.setalbedo(_albedo);
}
void SticsPriestleyTaylorOriginalComponent::setlatentHeat(double _latentHeat)
{
    _NetRadiationEquilibrium.setlatentHeat(_latentHeat);
}
void SticsPriestleyTaylorOriginalComponent::settransmissionCoefficient(double _transmissionCoefficient)
{
    _NetRadiationEquilibrium.settransmissionCoefficient(_transmissionCoefficient);
}
void SticsPriestleyTaylorOriginalComponent::setnetLongwaveConstant(double _netLongwaveConstant)
{
    _NetRadiationEquilibrium.setnetLongwaveConstant(_netLongwaveConstant);
}
void SticsPriestleyTaylorOriginalComponent::setalphaPT(double _alphaPT)
{
    _PriestleyTaylorPotentialET.setalphaPT(_alphaPT);
}
void SticsPriestleyTaylorOriginalComponent::Calculate_Model(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex)
{
    _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
    _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
    _NetRadiationEquilibrium.Calculate_Model(s, s1, r, a, ex);
    _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
    _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPriestleyTaylorOriginalComponent::SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent& toCopy)
{
    atmosphericPressure = toCopy.getatmosphericPressure();
    albedo = toCopy.getalbedo();
    latentHeat = toCopy.getlatentHeat();
    transmissionCoefficient = toCopy.gettransmissionCoefficient();
    netLongwaveConstant = toCopy.getnetLongwaveConstant();
    alphaPT = toCopy.getalphaPT();
}
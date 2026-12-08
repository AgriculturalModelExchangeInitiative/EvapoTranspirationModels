#include "SticsPriestleyTaylorComponent.h"
using namespace Stics_ET_PriestleyTaylor;
SticsPriestleyTaylorComponent::SticsPriestleyTaylorComponent()
{
       
}


double SticsPriestleyTaylorComponent::getatmosphericPressure(){ return this->atmosphericPressure; }
double SticsPriestleyTaylorComponent::getalbedo(){ return this->albedo; }
double SticsPriestleyTaylorComponent::getlatentHeat(){ return this->latentHeat; }
double SticsPriestleyTaylorComponent::gettransmissionCoefficient(){ return this->transmissionCoefficient; }
double SticsPriestleyTaylorComponent::getnetLongwaveConstant(){ return this->netLongwaveConstant; }
double SticsPriestleyTaylorComponent::getalphaPT(){ return this->alphaPT; }

void SticsPriestleyTaylorComponent::setatmosphericPressure(double _atmosphericPressure)
{
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
}
void SticsPriestleyTaylorComponent::setalbedo(double _albedo)
{
    _NetRadiationEquilibrium.setalbedo(_albedo);
}
void SticsPriestleyTaylorComponent::setlatentHeat(double _latentHeat)
{
    _NetRadiationEquilibrium.setlatentHeat(_latentHeat);
}
void SticsPriestleyTaylorComponent::settransmissionCoefficient(double _transmissionCoefficient)
{
    _NetRadiationEquilibrium.settransmissionCoefficient(_transmissionCoefficient);
}
void SticsPriestleyTaylorComponent::setnetLongwaveConstant(double _netLongwaveConstant)
{
    _NetRadiationEquilibrium.setnetLongwaveConstant(_netLongwaveConstant);
}
void SticsPriestleyTaylorComponent::setalphaPT(double _alphaPT)
{
    _PriestleyTaylorPotentialET.setalphaPT(_alphaPT);
}
void SticsPriestleyTaylorComponent::Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex)
{
    _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
    _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
    _NetRadiationEquilibrium.Calculate_Model(s, s1, r, a, ex);
    _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
    _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPriestleyTaylorComponent::SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent& toCopy)
{
    atmosphericPressure = toCopy.getatmosphericPressure();
    albedo = toCopy.getalbedo();
    latentHeat = toCopy.getlatentHeat();
    transmissionCoefficient = toCopy.gettransmissionCoefficient();
    netLongwaveConstant = toCopy.getnetLongwaveConstant();
    alphaPT = toCopy.getalphaPT();
}
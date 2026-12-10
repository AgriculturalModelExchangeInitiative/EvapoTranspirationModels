#include "SticsPenmanComponent.h"
using namespace Stics_ET;
SticsPenmanComponent::SticsPenmanComponent()
{
       
}


double SticsPenmanComponent::getlatentHeat(){ return this->latentHeat; }
double SticsPenmanComponent::getlatitude(){ return this->latitude; }
double SticsPenmanComponent::getangstromA(){ return this->angstromA; }
double SticsPenmanComponent::getangstromB(){ return this->angstromB; }
double SticsPenmanComponent::getalbedo(){ return this->albedo; }

void SticsPenmanComponent::setlatentHeat(double _latentHeat)
{
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    _PenmanPotentialET.setlatentHeat(_latentHeat);
}
void SticsPenmanComponent::setlatitude(double _latitude)
{
    _ExtraterrestrialRadiation.setlatitude(_latitude);
}
void SticsPenmanComponent::setangstromA(double _angstromA)
{
    _InsolationFraction.setangstromA(_angstromA);
}
void SticsPenmanComponent::setangstromB(double _angstromB)
{
    _InsolationFraction.setangstromB(_angstromB);
}
void SticsPenmanComponent::setalbedo(double _albedo)
{
    _NetRadiation.setalbedo(_albedo);
}
void SticsPenmanComponent::Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex)
{
    _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
    _SaturationVapourPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
    _ExtraterrestrialRadiation.Calculate_Model(s, s1, r, a, ex);
    _InsolationFraction.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPenmanComponent::SticsPenmanComponent(SticsPenmanComponent& toCopy)
{
    latentHeat = toCopy.getlatentHeat();
    latitude = toCopy.getlatitude();
    angstromA = toCopy.getangstromA();
    angstromB = toCopy.getangstromB();
    albedo = toCopy.getalbedo();
}
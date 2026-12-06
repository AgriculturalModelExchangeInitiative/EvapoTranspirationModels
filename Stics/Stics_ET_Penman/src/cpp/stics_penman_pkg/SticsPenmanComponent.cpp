#include "SticsPenmanComponent.h"
using namespace stics_penman_pkg;
SticsPenmanComponent::SticsPenmanComponent()
{
       
}


double SticsPenmanComponent::getatmosphericPressure(){ return this->atmosphericPressure; }
bool SticsPenmanComponent::getprescribeLatentHeat(){ return this->prescribeLatentHeat; }
double SticsPenmanComponent::getlatentHeatPrescribed(){ return this->latentHeatPrescribed; }
double SticsPenmanComponent::getlatitude(){ return this->latitude; }
double SticsPenmanComponent::getangstromA(){ return this->angstromA; }
double SticsPenmanComponent::getangstromB(){ return this->angstromB; }
double SticsPenmanComponent::getalbedo(){ return this->albedo; }

void SticsPenmanComponent::setatmosphericPressure(double _atmosphericPressure)
{
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
}
void SticsPenmanComponent::setprescribeLatentHeat(bool _prescribeLatentHeat)
{
    _LatentHeatOfVaporization.setprescribeLatentHeat(_prescribeLatentHeat);
}
void SticsPenmanComponent::setlatentHeatPrescribed(double _latentHeatPrescribed)
{
    _LatentHeatOfVaporization.setlatentHeatPrescribed(_latentHeatPrescribed);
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
    _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
    _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
    _SaturationVapourPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _LatentHeatOfVaporization.Calculate_Model(s, s1, r, a, ex);
    _ExtraterrestrialRadiation.Calculate_Model(s, s1, r, a, ex);
    _InsolationFraction.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _PenmanReferenceET.Calculate_Model(s, s1, r, a, ex);
}
SticsPenmanComponent::SticsPenmanComponent(SticsPenmanComponent& toCopy)
{
    atmosphericPressure = toCopy.getatmosphericPressure();
    prescribeLatentHeat = toCopy.getprescribeLatentHeat();
    latentHeatPrescribed = toCopy.getlatentHeatPrescribed();
    latitude = toCopy.getlatitude();
    angstromA = toCopy.getangstromA();
    angstromB = toCopy.getangstromB();
    albedo = toCopy.getalbedo();
}
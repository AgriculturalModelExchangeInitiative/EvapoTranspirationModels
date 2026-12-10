#include "SticsPenmanOriginalComponent.h"
using namespace Stics_ET;
SticsPenmanOriginalComponent::SticsPenmanOriginalComponent()
{
       
}


double SticsPenmanOriginalComponent::getatmosphericPressure(){ return this->atmosphericPressure; }
bool SticsPenmanOriginalComponent::getprescribeLatentHeat(){ return this->prescribeLatentHeat; }
double SticsPenmanOriginalComponent::getlatentHeatPrescribed(){ return this->latentHeatPrescribed; }
double SticsPenmanOriginalComponent::getlatitude(){ return this->latitude; }
double SticsPenmanOriginalComponent::getangstromA(){ return this->angstromA; }
double SticsPenmanOriginalComponent::getangstromB(){ return this->angstromB; }
double SticsPenmanOriginalComponent::getalbedo(){ return this->albedo; }

void SticsPenmanOriginalComponent::setatmosphericPressure(double _atmosphericPressure)
{
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
}
void SticsPenmanOriginalComponent::setprescribeLatentHeat(bool _prescribeLatentHeat)
{
    _LatentHeatOfVaporization.setprescribeLatentHeat(_prescribeLatentHeat);
}
void SticsPenmanOriginalComponent::setlatentHeatPrescribed(double _latentHeatPrescribed)
{
    _LatentHeatOfVaporization.setlatentHeatPrescribed(_latentHeatPrescribed);
}
void SticsPenmanOriginalComponent::setlatitude(double _latitude)
{
    _ExtraterrestrialRadiation.setlatitude(_latitude);
}
void SticsPenmanOriginalComponent::setangstromA(double _angstromA)
{
    _InsolationFraction.setangstromA(_angstromA);
}
void SticsPenmanOriginalComponent::setangstromB(double _angstromB)
{
    _InsolationFraction.setangstromB(_angstromB);
}
void SticsPenmanOriginalComponent::setalbedo(double _albedo)
{
    _NetRadiation.setalbedo(_albedo);
}
void SticsPenmanOriginalComponent::Calculate_Model(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex)
{
    _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
    _LatentHeatOfVaporization.Calculate_Model(s, s1, r, a, ex);
    _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
    _SaturationVapourPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _ExtraterrestrialRadiation.Calculate_Model(s, s1, r, a, ex);
    _InsolationFraction.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPenmanOriginalComponent::SticsPenmanOriginalComponent(SticsPenmanOriginalComponent& toCopy)
{
    atmosphericPressure = toCopy.getatmosphericPressure();
    prescribeLatentHeat = toCopy.getprescribeLatentHeat();
    latentHeatPrescribed = toCopy.getlatentHeatPrescribed();
    latitude = toCopy.getlatitude();
    angstromA = toCopy.getangstromA();
    angstromB = toCopy.getangstromB();
    albedo = toCopy.getalbedo();
}